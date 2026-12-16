import { useEffect, useState } from "react";
import type { BalanceDto, HolidayRequestDto } from "../api/Api.ts";
import { api, errorMessage } from "../auth";
import { accountName, formatDate, hoursToDays } from "../format";

export default function HolidayPage() {
    const [balance, setBalance] = useState<BalanceDto>();
    const [requests, setRequests] = useState<HolidayRequestDto[]>([]);
    const [startDate, setStartDate] = useState("");
    const [endDate, setEndDate] = useState("");
    const [account, setAccount] = useState("Weeks1To5");
    const [comment, setComment] = useState("");
    const [error, setError] = useState("");

    async function load() {
        const [balanceResponse, requestsResponse] = await Promise.all([
            api.holiday.holidayGetMyBalance(),
            api.holiday.holidayGetMyRequests(),
        ]);
        setBalance(balanceResponse.data);
        setRequests(requestsResponse.data);
    }

    useEffect(() => {
        void load();
    }, []);

    async function handleCreate(event: React.FormEvent) {
        event.preventDefault();
        setError("");

        try {
            await api.holiday.holidayCreateRequest({ startDate, endDate, account, comment });
            setStartDate("");
            setEndDate("");
            setComment("");
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    async function handleCancel(id: string) {
        try {
            await api.holiday.holidayCancelRequest(id);
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    return (
        <div className="flex flex-col gap-6">
            <h1 className="text-2xl font-bold">My holiday</h1>

            <div className="stats bg-base-200">
                <div className="stat">
                    <div className="stat-title">Weeks 1-5 available</div>
                    <div className="stat-value">{balance?.weeks1To5RemainingHours ?? 0} h</div>
                    <div className="stat-desc">≈ {hoursToDays(balance?.weeks1To5RemainingHours)} days</div>
                </div>
                <div className="stat">
                    <div className="stat-title">6th week available</div>
                    <div className="stat-value">{balance?.week6RemainingHours ?? 0} h</div>
                    <div className="stat-desc">≈ {hoursToDays(balance?.week6RemainingHours)} days</div>
                </div>
            </div>

            <form className="card bg-base-200" onSubmit={handleCreate}>
                <div className="card-body">
                    <h2 className="card-title">Request holiday</h2>
                    <div className="flex flex-wrap gap-3 items-end">
                        <label className="flex flex-col gap-1">
                            From
                            <input className="input" type="date" value={startDate}
                                   onChange={e => setStartDate(e.target.value)} required />
                        </label>
                        <label className="flex flex-col gap-1">
                            To
                            <input className="input" type="date" value={endDate}
                                   onChange={e => setEndDate(e.target.value)} required />
                        </label>
                        <label className="flex flex-col gap-1">
                            Account
                            <select className="select" value={account} onChange={e => setAccount(e.target.value)}>
                                <option value="Weeks1To5">Weeks 1-5</option>
                                <option value="Week6">6th week</option>
                            </select>
                        </label>
                        <label className="flex flex-col gap-1 grow">
                            Comment
                            <input className="input w-full" type="text" value={comment}
                                   onChange={e => setComment(e.target.value)} />
                        </label>
                        <button className="btn btn-primary" type="submit">Send request</button>
                    </div>
                    {error && <p className="text-error">{error}</p>}
                </div>
            </form>

            <div>
                <h2 className="text-xl font-bold mb-2">My requests</h2>
                <table className="table bg-base-200">
                    <thead>
                    <tr><th>From</th><th>To</th><th>Account</th><th>Hours</th><th>Status</th><th>Reason</th><th></th></tr>
                    </thead>
                    <tbody>
                    {requests.map(r => (
                        <tr key={r.holidayRequestId}>
                            <td>{formatDate(r.startDate)}</td>
                            <td>{formatDate(r.endDate)}</td>
                            <td>{accountName(r.account)}</td>
                            <td>{r.hours}</td>
                            <td>{r.status}</td>
                            <td>{r.decisionReason}</td>
                            <td>
                                {(r.status === "Pending" || r.status === "Approved") &&
                                    <button className="btn btn-xs" onClick={() => handleCancel(r.holidayRequestId!)}>Cancel</button>}
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>

            <div>
                <h2 className="text-xl font-bold mb-2">Holiday periods</h2>
                <table className="table bg-base-200">
                    <thead>
                    <tr><th>Account</th><th>Earned</th><th>Usable</th><th>Earned h</th><th>Used h</th><th>Paid out h</th><th>Remaining h</th><th>Expires</th></tr>
                    </thead>
                    <tbody>
                    {balance?.periods?.map(p => (
                        <tr key={p.account! + p.earnedFrom}>
                            <td>{accountName(p.account)}</td>
                            <td>{formatDate(p.earnedFrom)} - {formatDate(p.earnedTo)}</td>
                            <td>{formatDate(p.usableFrom)}</td>
                            <td>{p.earnedHours}</td>
                            <td>{p.usedHours}</td>
                            <td>{p.paidOutHours}</td>
                            <td>{p.remainingHours}</td>
                            <td>{formatDate(p.usableTo)}</td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>
        </div>
    );
}
