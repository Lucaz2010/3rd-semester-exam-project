export function formatDate(date?: string) {
    return date ? new Date(date).toLocaleDateString("da-DK") : "";
}

export function hoursToDays(hours?: number) {
    return ((hours ?? 0) / 7.4).toFixed(1);
}

export function accountName(account?: string) {
    return account === "Week6" ? "6th week" : "Weeks 1-5";
}
