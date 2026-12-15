import { createBrowserRouter, Navigate, RouterProvider } from "react-router";
import Layout from "./components/Layout";
import RequireRole from "./components/RequireRole";
import LoginPage from "./pages/LoginPage";
import HolidayPage from "./pages/HolidayPage";
import AccountingPage from "./pages/AccountingPage";
import AdminPage from "./pages/AdminPage";
import { getUser } from "./auth";

function Home() {
    const user = getUser();
    if (!user) return <Navigate to="/login" />;
    if (user.role === "Admin") return <Navigate to="/admin" />;
    if (user.role === "Accounting") return <Navigate to="/accounting" />;
    return <Navigate to="/holiday" />;
}

const router = createBrowserRouter([
    {
        element: <Layout />,
        children: [
            {
                path: "/",
                element: <Home />
            },
            {
                path: "/login",
                element: <LoginPage />
            },
            {
                path: "/holiday",
                element: <RequireRole roles={["Employee", "Accounting", "Admin"]}><HolidayPage /></RequireRole>
            },
            {
                path: "/accounting",
                element: <RequireRole roles={["Accounting", "Admin"]}><AccountingPage /></RequireRole>
            },
            {
                path: "/admin",
                element: <RequireRole roles={["Admin"]}><AdminPage /></RequireRole>
            },
        ],
    },
]);

export default function App() {
    return <RouterProvider router={router} />
}
