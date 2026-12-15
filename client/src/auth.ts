import { Api, type LoginResponseDto } from "./api/Api.ts";

export function getUser(): LoginResponseDto | null {
    const user = sessionStorage.getItem("user");
    return user ? JSON.parse(user) : null;
}

export function saveUser(user: LoginResponseDto) {
    sessionStorage.setItem("user", JSON.stringify(user));
}

export function logout() {
    sessionStorage.removeItem("user");
}

export const api = new Api({
    baseUrl: import.meta.env.VITE_API_URL ?? "http://localhost:5190",
    securityWorker: () => {
        const token = getUser()?.token;
        return token ? { headers: { Authorization: `Bearer ${token}` } } : {};
    },
});

export function errorMessage(error: unknown): string {
    const problem = (error as { error?: { title?: string } })?.error;
    return problem?.title ?? "Something went wrong.";
}
