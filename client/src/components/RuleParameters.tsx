import { useEffect, useState } from "react";
import type { RuleParameterDto } from "../api/Api.ts";
import { api, errorMessage } from "../auth";
import { formatDate } from "../format";

const ruleNames: Record<string, string> = {
    Weeks1To5DaysPerMonth: "Weeks 1-5: days earned per month",
    Week6HoursPerMonth: "6th week: hours earned per month (full time)",
    NoticeMonthsOther: "Notice in months: other holiday",
    NoticeMonthsMainHoliday: "Notice in months: main holiday",
    MainHolidayDays: "Main holiday: minimum working days",
    MainHolidayFirstMonth: "Main holiday: first month (5 = May)",
    MainHolidayLastMonth: "Main holiday: last month (9 = September)",
};

export default function RuleParameters() {
    const [parameters, setParameters] = useState<RuleParameterDto[]>([]);
    const [key, setKey] = useState("Weeks1To5DaysPerMonth");
    const [value, setValue] = useState(2.08);
    const [effectiveFrom, setEffectiveFrom] = useState("");
    const [error, setError] = useState("");

    async function load() {
        const response = await api.rule.ruleGetParameters();
        setParameters(response.data);
    }

    useEffect(() => {
        void load();
    }, []);

    async function handleAdd(event: React.FormEvent) {
        event.preventDefault();
        setError("");

        try {
            await api.rule.ruleAddParameter({ key, value, effectiveFrom });
            setEffectiveFrom("");
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    return (
        <div className="flex flex-col gap-3">
            <h2 className="text-xl font-bold">Holiday rules</h2>
            <p className="text-sm">
                A new value applies from its start date. Old values are kept, so past holiday years are never changed.
            </p>

            <form className="card bg-base-200" onSubmit={handleAdd}>
                <div className="card-body flex flex-wrap flex-row gap-3 items-end">
                    <label className="flex flex-col gap-1">
                        Rule
                        <select className="select" value={key} onChange={e => setKey(e.target.value)}>
                            {Object.entries(ruleNames).map(([k, name]) => <option key={k} value={k}>{name}</option>)}
                        </select>
                    </label>
                    <label className="flex flex-col gap-1">
                        New value
                        <input className="input w-28" type="number" step="0.001" min="0" value={value}
                               onChange={e => setValue(Number(e.target.value))} required />
                    </label>
                    <label className="flex flex-col gap-1">
                        Effective from
                        <input className="input" type="date" value={effectiveFrom}
                               onChange={e => setEffectiveFrom(e.target.value)} required />
                    </label>
                    <button className="btn btn-primary" type="submit">Add value</button>
                    {error && <p className="text-error w-full">{error}</p>}
                </div>
            </form>

            <table className="table bg-base-200">
                <thead>
                <tr><th>Rule</th><th>Value</th><th>Effective from</th><th>Added</th></tr>
                </thead>
                <tbody>
                {parameters.map(p => (
                    <tr key={p.ruleParameterId}>
                        <td>{ruleNames[p.key ?? ""] ?? p.key}</td>
                        <td>{p.value}</td>
                        <td>{formatDate(p.effectiveFrom)}</td>
                        <td>{formatDate(p.createdAt)}</td>
                    </tr>
                ))}
                </tbody>
            </table>
        </div>
    );
}
