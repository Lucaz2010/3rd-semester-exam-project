import { Link, Outlet, useNavigate } from "react-router";
import { getUser, logout } from "../auth";

export default function Layout() {
    const navigate = useNavigate();
    const user = getUser();

    function handleLogout() {
        logout();
        navigate("/login");
    }

    return (
        <>
            <header className="navbar bg-base-200 px-4">
                <Link to="/" className="flex-1 text-xl font-bold">Business Esbjerg Holiday</Link>
                {user && (
                    <nav className="flex gap-2 items-center">
                        <Link to="/holiday" className="btn btn-ghost btn-sm">My holiday</Link>
                        {(user.role === "Accounting" || user.role === "Admin") &&
                            <Link to="/accounting" className="btn btn-ghost btn-sm">Accounting</Link>}
                        {user.role === "Admin" &&
                            <Link to="/admin" className="btn btn-ghost btn-sm">Admin</Link>}
                        <span className="text-sm">{user.username} ({user.role})</span>
                        <button className="btn btn-outline btn-sm" onClick={handleLogout}>Log out</button>
                    </nav>
                )}
            </header>
            <main className="max-w-5xl mx-auto p-4">
                <Outlet />
            </main>
        </>
    );
}
