import type { ReactNode } from "react";
import { Navigate } from "react-router";
import { getUser } from "../auth";

export default function RequireRole({ roles, children }: { roles: string[], children: ReactNode }) {
    const user = getUser();
    if (!user) return <Navigate to="/login" />;
    if (!roles.includes(user.role ?? "")) return <Navigate to="/" />;
    return children;
}
