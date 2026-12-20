export type Show = {
  id: number;
  title: string;
  description: string;
  eventDate: string;
  price: number;
  location: string;
  capacity: number;
  isActive: boolean;
};
export type Member = {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  isActive: boolean;
};
export type Session = Member & { token: string; expiresAt: string };
export type Booking = {
  id: number;
  eventTitle: string;
  eventDate: string;
  fullName: string;
  status: string;
  totalPrice: number;
  ticketCount: number;
  eventLocation: string;
};
export type Page<T> = { items: T[]; totalCount: number; totalPages: number };
export async function api<T>(
  path: string,
  method = "GET",
  body?: unknown,
): Promise<T> {
  const login = path === "Auth/login" || path === "Auth/register";
  const token = JSON.parse(sessionStorage.getItem("nv") || "null")?.token;
  const res = await fetch("/api/" + path, {
    method,
    headers: {
      ...(token && !login ? { Authorization: "Bearer " + token } : {}),
      ...(body ? { "Content-Type": "application/json" } : {}),
    },
    body: body ? JSON.stringify(body) : undefined,
  });
  const raw = await res.text();
  let data;
  try {
    data = JSON.parse(raw);
  } catch {}
  if (res.status === 401 && !login) window.dispatchEvent(new Event("expired"));
  if (!res.ok)
    throw Error(
      res.status >= 500
        ? "API ilə əlaqəni yoxla. Docker Desktop işləməlidir."
        : res.status === 401
          ? login
            ? "E-poçt və ya şifrə yanlışdır."
            : "Yenidən daxil ol."
          : res.status === 403
            ? "Bu əməliyyat üçün icazən yoxdur."
            : data?.errors
              ? Object.values(data.errors).flat().join(" ")
              : data?.detail ||
                data?.message ||
                "Sorğu alınmadı (" + res.status + ")",
    );
  return data as T;
}
export const date = (s: string) =>
  new Date(s + (/Z|[+-]\d\d:\d\d$/.test(s) ? "" : "Z"));
export const when = (s: string) => {
  const d = date(s);
  const months =
    "yanvar fevral mart aprel may iyun iyul avqust sentyabr oktyabr noyabr dekabr".split(
      " ",
    );
  return (
    d.getDate() +
    " " +
    months[d.getMonth()] +
    " " +
    d.getFullYear() +
    " · " +
    d.toTimeString().slice(0, 5)
  );
};
export const money = (n: number) =>
  n ? n.toLocaleString("az-AZ", { maximumFractionDigits: 2 }) + " ₼" : "Pulsuz";
