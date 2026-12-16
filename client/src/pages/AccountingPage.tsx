import { useEffect, useState } from "react";
import type { BalanceDto, HolidayRequestDto } from "../api/Api.ts";
import { api, errorMessage } from "../auth";
import { accountName, formatDate, hoursToDays } from "../format";
import PayoutForm from "../components/PayoutForm";

export default function AccountingPage() {
    const [pending, setPending] = useState<HolidayRequestDto[]>([]);
    const [approved, setApproved] = useState<HolidayRequestDto[]>([]);
    const [balances, setBalances] = useState<BalanceDto[]>([]);
    const [error, setError] = useState("");

    async function load() {
        const [pendingResponse, approvedResponse, balancesResponse] = await Promise.all([
            api.holiday.holidayGetRequests({ status: "Pending" }),
            api.holiday.holidayGetRequests({ status: "Approved" }),
            api.holiday.holidayGetAllBalances(),
        ]);
        const today = new Date().toISOString().slice(0, 10);
        setPending(pendingResponse.data);
        setApproved(approvedResponse.data.filter(r => r.startDate!.slice(0, 10) > today));
        setBalances(balancesResponse.data);
    }

    useEffect(() => {
        void load();
    }, []);

    async function handleApprove(id: string) {
        setError("");
        try {
            await api.holiday.holidayApproveRequest(id);
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    async function handleReject(id: string) {
        const reason = prompt("Reason for rejecting:");
        if (!reason) return;

        setError("");
        try {
            await api.holiday.holidayRejectRequest(id, { reason });
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    async function handleEmployerCancel(id: string) {
        const reason = prompt("Reason for cancelling this approved holiday:");
        if (!reason) return;

        setError("");
        try {
            await api.holiday.holidayEmployerCancelRequest(id, { reason });
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    async function handleEmploymentEnd(userId: string) {
        const employmentEnd = prompt("Last day of employment (yyyy-mm-dd):");
        if (!employmentEnd) return;

        setError("");
        try {
            await api.user.userSetEmploymentEnd(userId, { employmentEnd });
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    return (
        <div className="flex flex-col gap-6">
            <h1 className="text-2xl font-bold">Accounting</h1>
            {error && <p className="text-error">{error}</p>}

            <div>
                <h2 className="text-xl font-bold mb-2">Pending requests</h2>
                <table className="table bg-base-200">
                    <thead>
                    <tr><th>Employee</th><th>From</th><th>To</th><th>Account</th><th>Hours</th><th>Comment</th><th></th></tr>
                    </thead>
                    <tbody>
                    {pending.length === 0 && <tr><td colSpan={7}>No pending requests.</td></tr>}
                    {pending.map(r => (
                        <tr key={r.holidayRequestId}>
                            <td>{r.username}</td>
                            <td>{formatDate(r.startDate)}</td>
                            <td>{formatDate(r.endDate)}</td>
                            <td>{accountName(r.account)}</td>
                            <td>{r.hours}</td>
                            <td>{r.comment}</td>
                            <td className="flex gap-1">
                                <button className="btn btn-success btn-xs" onClick={() => handleApprove(r.holidayRequestId!)}>Approve</button>
                                <button className="btn btn-error btn-xs" onClick={() => handleReject(r.holidayRequestId!)}>Reject</button>
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>

            <div>
                <h2 className="text-xl font-bold mb-2">Upcoming approved holiday</h2>
                <table className="table bg-base-200">
                    <thead>
                    <tr><th>Employee</th><th>From</th><th>To</th><th>Account</th><th>Hours</th><th></th></tr>
                    </thead>
                    <tbody>
                    {approved.length === 0 && <tr><td colSpan={6}>No upcoming approved holiday.</td></tr>}
                    {approved.map(r => (
                        <tr key={r.holidayRequestId}>
                            <td>{r.username}</td>
                            <td>{formatDate(r.startDate)}</td>
                            <td>{formatDate(r.endDate)}</td>
                            <td>{accountName(r.account)}</td>
                            <td>{r.hours}</td>
                            <td>
                                <button className="btn btn-warning btn-xs" onClick={() => handleEmployerCancel(r.holidayRequestId!)}>Cancel</button>
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>

            <div>
                <h2 className="text-xl font-bold mb-2">Employee balances</h2>
                <table className="table bg-base-200">
                    <thead>
                    <tr><th>Employee</th><th>Weeks 1-5</th><th>6th week</th><th>Next expiry</th><th></th></tr>
                    </thead>
                    <tbody>
                    {balances.map(b => {
                        const today = new Date().toISOString();
                        const next = b.periods
                            ?.filter(p => (p.remainingHours ?? 0) > 0 && p.usableTo! >= today)
                            .sort((a, c) => a.usableTo!.localeCompare(c.usableTo!))[0];
                        return (
                            <tr key={b.userId}>
                                <td>{b.username}</td>
                                <td>{b.weeks1To5RemainingHours} h (≈ {hoursToDays(b.weeks1To5RemainingHours)} days)</td>
                                <td>{b.week6RemainingHours} h (≈ {hoursToDays(b.week6RemainingHours)} days)</td>
                                <td>{next && `${next.remainingHours} h ${accountName(next.account)} expires ${formatDate(next.usableTo)}`}</td>
                                <td>
                                    <button className="btn btn-xs" onClick={() => handleEmploymentEnd(b.userId!)}>Leaves company</button>
                                </td>
                            </tr>
                        );
                    })}
                    </tbody>
                </table>
            </div>

            <PayoutForm balances={balances} onSaved={load} />
        </div>
    );
}
