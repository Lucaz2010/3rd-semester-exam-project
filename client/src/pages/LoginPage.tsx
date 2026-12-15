import { useState } from "react";
import { useNavigate } from "react-router";
import { api, errorMessage, saveUser } from "../auth";

export default function LoginPage() {
    const navigate = useNavigate();

    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    async function handleLogin(event: React.FormEvent) {
        event.preventDefault();
        setError("");

        try {
            const response = await api.user.userLogin({ username, password });
            saveUser(response.data);
            navigate("/");
        } catch (error) {
            setError(errorMessage(error));
        }
    }

    return (
        <div className="card bg-base-200 max-w-sm mx-auto mt-10">
            <form className="card-body gap-3" onSubmit={handleLogin}>
                <h1 className="card-title">Login</h1>

                <label className="flex flex-col gap-1">
                    Username
                    <input className="input w-full" type="text" value={username}
                           onChange={e => setUsername(e.target.value)} required />
                </label>

                <label className="flex flex-col gap-1">
                    Password
                    <input className="input w-full" type="password" value={password}
                           onChange={e => setPassword(e.target.value)} required />
                </label>

                {error && <p className="text-error">{error}</p>}

                <button className="btn btn-primary" type="submit">Login</button>
            </form>
        </div>
    );
}
