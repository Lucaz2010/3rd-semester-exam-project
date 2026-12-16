import { useEffect, useState } from "react";
import type { BalanceDto, PayoutDto } from "../api/Api.ts";
import { api, errorMessage } from "../auth";
import { accountName, formatDate } from "../format";

const reasons = [
    "Leaving the company",
    "5th week not taken or transferred",
    "Week 6 not used by 30 April",
    "Holiday obstacle (illness, parental leave)",
];

export default function PayoutForm({ balances, onSaved }: { balances: BalanceDto[], onSaved: () => void }) {
    const [payouts, setPayouts] = useState<PayoutDto[]>([]);
    const [userId, setUserId] = useState("");
    const [periodKey, setPeriodKey] = useState("");
    const [hours, setHours] = useState(0);
    const [reason, setReason] = useState(reasons[0]);
    const [error, setError] = useState("");

    const periods = balances.find(b => b.userId === userId)?.periods
        ?.filter(p => (p.remainingHours ?? 0) > 0) ?? [];
    const period = periods.find(p => p.account! + p.earnedFrom === periodKey);

    async function load() {
        const response = await api.holiday.holidayGetPayouts();
        setPayouts(response.data);
    }

    useEffect(() => {
        void load();
    }, []);

    async function handleSave(event: React.FormEvent) {
        event.preventDefault();
        if (!period) return;
        setError("");

        try {
            await api.holiday.holidayRegisterPayout({
                userId,
                account: period.account!,
                periodEarnedFrom: period.earnedFrom!,
                hours,
                reason,
            });
            setPeriodKey("");
            await load();
            onSaved();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    function username(id?: string) {
        return balances.find(b => b.userId === id)?.username ?? "";
    }

    return (
        <div className="flex flex-col gap-3">
            <h2 className="text-xl font-bold">Payouts</h2>
            <p className="text-sm">Hours that are paid out instead of taken as time off. The amount in DKK is handled by payroll.</p>

            <form className="card bg-base-200" onSubmit={handleSave}>
                <div className="card-body flex flex-wrap flex-row gap-3 items-end">
                    <label className="flex flex-col gap-1">
                        Employee
                        <select className="select" value={userId} onChange={e => { setUserId(e.target.value); setPeriodKey(""); }} required>
                            <option value="">Choose</option>
                            {balances.map(b => <option key={b.userId} value={b.userId}>{b.username}</option>)}
                        </select>
                    </label>
                    <label className="flex flex-col gap-1">
                        Period
                        <select className="select" value={periodKey} required
                                onChange={e => {
                                    setPeriodKey(e.target.value);
                                    setHours(periods.find(p => p.account! + p.earnedFrom === e.target.value)?.remainingHours ?? 0);
                                }}>
                            <option value="">Choose</option>
                            {periods.map(p => (
                                <option key={p.account! + p.earnedFrom} value={p.account! + p.earnedFrom}>
                                    {accountName(p.account)} earned {formatDate(p.earnedFrom)} ({p.remainingHours} h left)
                                </option>
                            ))}
                        </select>
                    </label>
                    <label className="flex flex-col gap-1">
                        Hours
                        <input className="input w-24" type="number" step="0.01" min="0.01" value={hours}
                               onChange={e => setHours(Number(e.target.value))} required />
                    </label>
                    <label className="flex flex-col gap-1">
                        Reason
                        <select className="select" value={reason} onChange={e => setReason(e.target.value)}>
                            {reasons.map(r => <option key={r}>{r}</option>)}
                        </select>
                    </label>
                    <button className="btn btn-primary" type="submit">Register payout</button>
                    {error && <p className="text-error w-full">{error}</p>}
                </div>
            </form>

            <table className="table bg-base-200">
                <thead>
                <tr><th>Employee</th><th>Account</th><th>Period</th><th>Hours</th><th>Reason</th><th>Registered</th></tr>
                </thead>
                <tbody>
                {payouts.length === 0 && <tr><td colSpan={6}>No payouts.</td></tr>}
                {payouts.map(p => (
                    <tr key={p.payoutId}>
                        <td>{username(p.userId)}</td>
                        <td>{accountName(p.account)}</td>
                        <td>{formatDate(p.periodEarnedFrom)}</td>
                        <td>{p.hours}</td>
                        <td>{p.reason}</td>
                        <td>{formatDate(p.createdAt)}</td>
                    </tr>
                ))}
                </tbody>
            </table>
        </div>
    );
}
