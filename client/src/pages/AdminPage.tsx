import { useEffect, useState } from "react";
import type { UserDto } from "../api/Api.ts";
import { api, errorMessage } from "../auth";
import { formatDate } from "../format";
import RuleParameters from "../components/RuleParameters";

export default function AdminPage() {
    const [users, setUsers] = useState<UserDto[]>([]);
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [role, setRole] = useState("Employee");
    const [employmentStart, setEmploymentStart] = useState("");
    const [fridayHours, setFridayHours] = useState(7);
    const [error, setError] = useState("");

    async function load() {
        const response = await api.user.userGetUsers();
        setUsers(response.data);
    }

    useEffect(() => {
        void load();
    }, []);

    async function handleCreate(event: React.FormEvent) {
        event.preventDefault();
        setError("");

        try {
            await api.user.userCreateUser({ username, password, role, employmentStart, fridayHours });
            setUsername("");
            setPassword("");
            await load();
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    return (
        <div className="flex flex-col gap-6">
            <h1 className="text-2xl font-bold">Admin</h1>

            <form className="card bg-base-200" onSubmit={handleCreate}>
                <div className="card-body">
                    <h2 className="card-title">Create user</h2>
                    <div className="flex flex-wrap gap-3 items-end">
                        <label className="flex flex-col gap-1">
                            Username
                            <input className="input" value={username} onChange={e => setUsername(e.target.value)} required />
                        </label>
                        <label className="flex flex-col gap-1">
                            Password
                            <input className="input" type="password" value={password}
                                   onChange={e => setPassword(e.target.value)} required minLength={8} />
                        </label>
                        <label className="flex flex-col gap-1">
                            Role
                            <select className="select" value={role} onChange={e => setRole(e.target.value)}>
                                <option>Employee</option>
                                <option>Accounting</option>
                                <option>Admin</option>
                            </select>
                        </label>
                        <label className="flex flex-col gap-1">
                            Employment start
                            <input className="input" type="date" value={employmentStart}
                                   onChange={e => setEmploymentStart(e.target.value)} required />
                        </label>
                        <label className="flex flex-col gap-1">
                            Friday hours
                            <input className="input w-24" type="number" step="0.5" min="0" max="24" value={fridayHours}
                                   onChange={e => setFridayHours(Number(e.target.value))} />
                        </label>
                        <button className="btn btn-primary" type="submit">Create</button>
                    </div>
                    {error && <p className="text-error">{error}</p>}
                </div>
            </form>

            <table className="table bg-base-200">
                <thead>
                <tr><th>Username</th><th>Role</th><th>Employment start</th><th>Hours Mon-Fri</th></tr>
                </thead>
                <tbody>
                {users.map(u => (
                    <tr key={u.userId}>
                        <td>{u.username}</td>
                        <td>{u.role}</td>
                        <td>{formatDate(u.employmentStart)}</td>
                        <td>{u.mondayHours} / {u.tuesdayHours} / {u.wednesdayHours} / {u.thursdayHours} / {u.fridayHours}</td>
                    </tr>
                ))}
                </tbody>
            </table>

            <RuleParameters />
        </div>
    );
}
