import { useState as state, useEffect, useRef } from "react";
import { createRoot } from "react-dom/client";
import {
  Ticket,
  MapPin,
  CalendarDays,
  ArrowUpRight,
  Search,
  SlidersHorizontal,
  X,
  ChevronLeft,
  ChevronRight,
  UserRound,
  Plus,
} from "lucide-react";
import { api, date, money, when } from "./client";
import type { Session, Show, Booking, Member, Page } from "./client";
import { Wave, Art } from "./Art";
import "@fontsource-variable/manrope";
import "./style.css";

const tabs = ["Tədbirlər", "Biletlərim", "Rezervasiyalar", "İstifadəçilər"];
const labels: Record<string, string> = {
  Pending: "Gözləyir",
  Confirmed: "Təsdiqlənib",
  Cancelled: "Ləğv edilib",
};
const blank: Show = {
  id: 0,
  title: "",
  description: "",
  location: "",
  price: 0,
  capacity: 100,
  isActive: true,
  eventDate: "",
};
const localTime = (s: string) =>
  s
    ? new Date(+date(s) - date(s).getTimezoneOffset() * 60000)
        .toISOString()
        .slice(0, 16)
    : "";
function App() {
  const [user, setUser] = state<Session | null>(() =>
    JSON.parse(sessionStorage.getItem("nv") || "null"),
  );
  const admin = user?.role === "Admin";
  const [tab, T] = state(0),
    [page, P] = state(1),
    [query, Q] = state(""),
    [filters, F] = state(false),
    [modal, M] = state(""),
    [event, E] = state(blank),
    [qty, N] = state(1),
    [refresh, R] = state(0),
    [error, err] = state(""),
    [msg, notify] = state(""),
    [busy, B] = state(false),
    [loading, L] = state(true);
  const [data, D] = state<Page<Show | Member | Booking>>({
    items: [],
    totalCount: 0,
    totalPages: 0,
  });
  const dialog = useRef<HTMLDialogElement>(null);
  function open(m: string) {
    err("");
    M(m);
  }
  function go(t: number) {
    T(t);
    Q("");
    F(false);
    P(1);
    open("");
    R((x) => x + 1);
  }
  function logout() {
    setUser(null);
    sessionStorage.removeItem("nv");
    go(0);
  }
  useEffect(() => {
    const expire = () => {
      logout();
      notify("Sessiya bitdi. Yenidən daxil ol.");
    };
    window.addEventListener("expired", expire);
    const timer = user
      ? setTimeout(expire, Math.max(0, +new Date(user.expiresAt) - Date.now()))
      : undefined;
    return () => {
      clearTimeout(timer);
      window.removeEventListener("expired", expire);
    };
  }, [user]);
  useEffect(() => {
    if (msg) {
      const timer = setTimeout(() => notify(""), 4500);
      return () => clearTimeout(timer);
    }
  }, [msg]);
  useEffect(() => {
    if (modal) dialog.current?.showModal();
    else dialog.current?.close();
  }, [modal]);
  useEffect(() => {
    let live = true;
    L(true);
    err("");
    D({ items: [], totalCount: 0, totalPages: 0 });
    const path = ["Events", "Bookings/my-bookings", "Bookings", "Users"][tab];
    api<Page<Show | Booking | Member>>(
      path + "?PageSize=6&PageNumber=" + page + "&" + query,
    )
      .then((d) => {
        if (live) {
          if (!d.items.length && page > 1) P(page - 1);
          else D(d);
        }
      })
      .catch((e) => {
        if (live) err(e.message);
      })
      .finally(() => {
        if (live) L(false);
      });
    return () => {
      live = false;
    };
  }, [tab, page, query, refresh, user]);
  async function run(work: () => Promise<void>) {
    if (busy) return;
    B(true);
    err("");
    try {
      await work();
    } catch (e) {
      err((e as Error).message);
    } finally {
      B(false);
    }
  }
  function mutate(path: string, method: string, body: unknown, text: string) {
    run(async () => {
      await api(path, method, body);
      open("");
      notify(text);
      R((x) => x + 1);
    });
  }
  function search(f: HTMLFormElement) {
    const p = new URLSearchParams();
    new FormData(f).forEach((v, k) => {
      if (v) p.set(k, String(v));
    });
    if (p.get("SortBy") === "expensive") {
      p.set("SortBy", "Price");
      p.set("IsDescending", "true");
    }
    Q(p.toString());
    P(1);
    R((x) => x + 1);
  }
  const items = data.items;
  const auth = modal === "login" || modal === "register";
  return (
    <>
      <header>
        <nav>
          <button className="brand" onClick={() => go(0)}>
            <Ticket />
            NV<span>Bilet</span>
          </button>
          <div className="links">
            {tabs.slice(0, admin ? 4 : 2).map((s, i) => (
              <button
                key={s}
                className={tab === i ? "active" : ""}
                onClick={() => (i && !user ? open("login") : go(i))}
              >
                {s}
              </button>
            ))}
          </div>
          <button
            className="primary"
            onClick={() => open(user ? "profile" : "login")}
          >
            <UserRound size={17} />
            {user ? user.firstName : "Daxil ol"}
          </button>
        </nav>
      </header>
      <main>
        {tab === 0 && (
          <section className="hero">
            <Wave />
            <div className="copy">
              <small>NV PROJECTLAB &nbsp; / &nbsp; AFİŞA</small>
              <h1>
                Növbəti tədbirini
                <br />
                kəşf et<span>.</span>
              </h1>
            </div>
          </section>
        )}
        <form
          className="search"
          key={tab}
          onSubmit={(e) => {
            e.preventDefault();
            search(e.currentTarget);
          }}
        >
          <div className="bar">
            <Search />
            <input
              name="Search"
              aria-label="Axtarış"
              placeholder={tab === 3 ? "Ad və ya e-poçt" : "Tədbir axtar…"}
            />
            {!tab && (
              <label className="place">
                <MapPin />
                <input name="Location" placeholder="Məkan" aria-label="Məkan" />
              </label>
            )}
            <button
              type="button"
              aria-label="Filtrlər"
              aria-expanded={filters}
              onClick={() => F(!filters)}
            >
              <SlidersHorizontal size={19} />
            </button>
            <button className="primary">Axtar</button>
          </div>
          <div className="filters" hidden={!filters}>
            {tab === 0 ? (
              <>
                <label>
                  Min. qiymət
                  <input type="number" name="MinPrice" min="0" step=".01" />
                </label>
                <label>
                  Maks. qiymət
                  <input type="number" name="MaxPrice" min="0" step=".01" />
                </label>
                <label>
                  Tarixdən
                  <input type="date" name="StartDate" />
                </label>
                <label>
                  Sırala
                  <select name="SortBy">
                    <option value="">Tarix</option>
                    <option value="Price">Əvvəl ucuz</option>
                    <option value="expensive">Əvvəl bahalı</option>
                    <option value="Title">Ad</option>
                  </select>
                </label>
              </>
            ) : tab === 3 ? (
              <select aria-label="Rol" name="Role">
                <option value="">Bütün rollar</option>
                <option>Admin</option>
                <option>User</option>
              </select>
            ) : (
              <select name="Status" aria-label="Status">
                <option value="">Bütün statuslar</option>
                {Object.entries(labels).map(([v, s]) => (
                  <option key={v} value={v}>
                    {s}
                  </option>
                ))}
              </select>
            )}
            {admin && (tab === 0 || tab === 3) && (
              <select name="IsActive" aria-label="Aktivlik">
                <option value="">Hamısı</option>
                <option value="true">Aktiv</option>
                <option value="false">Deaktiv</option>
              </select>
            )}
            <button
              type="button"
              onClick={(e) => {
                e.currentTarget.form!.reset();
                Q("");
                P(1);
              }}
            >
              Təmizlə
            </button>
          </div>
        </form>
        <div className="row">
          <h2>
            {tabs[tab]} <em>{data.totalCount}</em>
          </h2>
          {admin && !tab && (
            <button
              className="primary"
              onClick={() => {
                E(blank);
                open("edit");
              }}
            >
              <Plus size={18} />
              Tədbir yarat
            </button>
          )}
        </div>
        {error && !modal && (
          <p role="alert">
            {error}{" "}
            <button onClick={() => R(refresh + 1)}>Yenidən yoxla</button>
          </p>
        )}
        {loading ? (
          <p>Yüklənir…</p>
        ) : !items.length && !error ? (
          <p>Nəticə tapılmadı.</p>
        ) : (
          <div className={tab ? "list" : "grid"}>
            {items.map((x) => {
              if ("title" in x)
                return (
                  <article key={x.id}>
                    <button
                      className="card"
                      onClick={() => {
                        E(x);
                        N(1);
                        open("show");
                      }}
                    >
                      <div className="poster">
                        <Art kind={x.id - 1} />
                        <strong>
                          {!x.isActive ? "Deaktiv" : money(x.price)}
                        </strong>
                      </div>
                      <div className="info">
                        <b>
                          {x.title}
                          <ArrowUpRight />
                        </b>
                        <span>
                          <CalendarDays />
                          {when(x.eventDate)}
                        </span>
                        <span>
                          <MapPin />
                          {x.location}
                        </span>
                      </div>
                    </button>
                    {admin && (
                      <div className="actions">
                        <button
                          onClick={() => {
                            E(x);
                            open("edit");
                          }}
                        >
                          Redaktə et
                        </button>
                        <button
                          onClick={() =>
                            confirm("Tədbir silinsin?") &&
                            mutate(
                              "Events/" + x.id,
                              "DELETE",
                              undefined,
                              "Tədbir silindi",
                            )
                          }
                        >
                          Sil
                        </button>
                      </div>
                    )}
                  </article>
                );
              if ("email" in x)
                return (
                  <article key={x.id}>
                    <div>
                      <b>
                        {x.firstName} {x.lastName}
                      </b>
                      <p>
                        {x.email} · {x.role} ·{" "}
                        {x.isActive ? "Aktiv" : "Deaktiv"}
                      </p>
                    </div>
                    {x.id !== Number(user?.id) && (
                      <div className="actions">
                        <button
                          disabled={busy}
                          onClick={() =>
                            confirm("Rol dəyişdirilsin?") &&
                            mutate(
                              "Users/" + x.id + "/role",
                              "PATCH",
                              { role: x.role === "Admin" ? 1 : 2 },
                              "Rol dəyişdi",
                            )
                          }
                        >
                          {x.role === "Admin" ? "User et" : "Admin et"}
                        </button>
                        <button
                          disabled={busy}
                          onClick={() =>
                            confirm("Hesabın aktivliyi dəyişdirilsin?") &&
                            mutate(
                              "Users/" + x.id + "/status",
                              "PATCH",
                              { isActive: !x.isActive },
                              "Hesab yeniləndi",
                            )
                          }
                        >
                          {x.isActive ? "Deaktiv et" : "Aktiv et"}
                        </button>
                      </div>
                    )}
                  </article>
                );
              return (
                <article key={x.id}>
                  <div>
                    <b>
                      {x.eventTitle} · {money(x.totalPrice)}
                    </b>
                    <p>
                      {when(x.eventDate)} · {x.eventLocation}
                    </p>
                    {tab === 2 && x.fullName + " · "}
                    {x.ticketCount} bilet · {labels[x.status]}
                  </div>
                  <div className="actions">
                    {tab === 2 && x.status === "Pending" && (
                      <button
                        disabled={busy}
                        onClick={() =>
                          mutate(
                            "Bookings/" + x.id + "/status",
                            "PATCH",
                            { status: 2 },
                            "Təsdiqləndi",
                          )
                        }
                      >
                        Təsdiqlə
                      </button>
                    )}
                    {x.status !== "Cancelled" && (
                      <button
                        disabled={busy}
                        onClick={() =>
                          confirm("Rezervasiya ləğv edilsin?") &&
                          mutate(
                            "Bookings/" +
                              x.id +
                              (tab === 2 ? "/status" : "/cancel"),
                            "PATCH",
                            tab === 2 ? { status: 3 } : undefined,
                            "Ləğv edildi",
                          )
                        }
                      >
                        Ləğv et
                      </button>
                    )}
                  </div>
                </article>
              );
            })}
          </div>
        )}
        {data.totalPages > 1 && (
          <div className="pages">
            <button
              disabled={page === 1}
              onClick={() => P(page - 1)}
              aria-label="Geri"
            >
              <ChevronLeft />
            </button>
            {page} / {data.totalPages}
            <button
              disabled={page >= data.totalPages}
              onClick={() => P(page + 1)}
              aria-label="İrəli"
            >
              <ChevronRight />
            </button>
          </div>
        )}
      </main>
      <dialog ref={dialog} onCancel={() => open("")}>
        <button className="close" aria-label="Bağla" onClick={() => open("")}>
          <X />
        </button>
        {auth && (
          <form
            key={modal}
            onSubmit={(e) => {
              e.preventDefault();
              const body = Object.fromEntries(new FormData(e.currentTarget));
              run(async () => {
                const u = await api<Session>("Auth/" + modal, "POST", body);
                sessionStorage.setItem("nv", JSON.stringify(u));
                setUser(u);
                go(0);
                notify("Xoş gəldin, " + u.firstName);
              });
            }}
          >
            <h2>{modal === "login" ? "Daxil ol" : "Qeydiyyat"}</h2>
            {modal === "register" && (
              <>
                <label>
                  Ad
                  <input required name="firstName" maxLength={50} />
                </label>
                <label>
                  Soyad
                  <input required name="lastName" maxLength={50} />
                </label>
              </>
            )}
            <label>
              E-poçt
              <input required type="email" name="email" autoComplete="email" />
            </label>
            <label>
              Şifrə
              <input
                required
                type="password"
                name="password"
                autoComplete={
                  modal === "login" ? "current-password" : "new-password"
                }
                minLength={8}
              />
            </label>
            {modal === "register" && (
              <label>
                Şifrəni təkrarla
                <input
                  type="password"
                  required
                  name="confirmPassword"
                  autoComplete="new-password"
                />
              </label>
            )}
            <button className="primary" disabled={busy}>
              {modal === "login" ? "Daxil ol" : "Hesab yarat"}
            </button>
            <button
              type="button"
              onClick={() => open(modal === "login" ? "register" : "login")}
            >
              {modal === "login" ? "Yeni hesab yarat" : "Girişə qayıt"}
            </button>
          </form>
        )}
        {modal === "profile" && user && (
          <>
            <h2>
              {user.firstName} {user.lastName}
            </h2>
            <p>
              {user.email} · {user.role}
            </p>
            <button onClick={logout}>Çıxış et</button>
          </>
        )}
        {modal === "edit" && (
          <form
            onSubmit={(e) => {
              e.preventDefault();
              const f = Object.fromEntries(new FormData(e.currentTarget));
              mutate(
                "Events" + (event.id ? "/" + event.id : ""),
                event.id ? "PUT" : "POST",
                {
                  ...f,
                  capacity: Number(f.capacity),
                  price: Number(f.price),
                  eventDate: new Date(String(f.eventDate)).toISOString(),
                  isActive: !!f.isActive,
                },
                "Tədbir yadda saxlanıldı",
              );
            }}
          >
            <h2>{event.id ? "Tədbiri redaktə et" : "Tədbir yarat"}</h2>
            <label>
              Ad
              <input
                required
                name="title"
                defaultValue={event.title}
                maxLength={150}
              />
            </label>
            <label>
              Təsvir
              <textarea
                required
                name="description"
                defaultValue={event.description}
                maxLength={1000}
              />
            </label>
            <label>
              Məkan
              <input required name="location" defaultValue={event.location} />
            </label>
            <label>
              Tarix və saat
              <input
                required
                type="datetime-local"
                name="eventDate"
                defaultValue={localTime(event.eventDate)}
              />
            </label>
            <label>
              Tutum
              <input
                required
                type="number"
                name="capacity"
                min="1"
                max="100000"
                defaultValue={event.capacity}
              />
            </label>
            <label>
              Qiymət (₼)
              <input
                required
                type="number"
                name="price"
                min="0"
                step=".01"
                defaultValue={event.price}
              />
            </label>
            {!!event.id && (
              <label>
                <input
                  type="checkbox"
                  name="isActive"
                  defaultChecked={event.isActive}
                />{" "}
                Aktiv
              </label>
            )}
            <button disabled={busy} className="primary">
              Yadda saxla
            </button>
          </form>
        )}
        {modal === "show" && (
          <>
            <h2>{event.title}</h2>
            <p>
              {when(event.eventDate)} · {event.location}
            </p>
            <p>{event.description}</p>
            <b>{money(event.price)}</b>
            {!event.isActive || date(event.eventDate) <= new Date() ? (
              <p>Rezervasiya bağlıdır.</p>
            ) : !user ? (
              <button className="primary" onClick={() => open("login")}>
                Rezervasiya üçün daxil ol
              </button>
            ) : (
              <form
                onSubmit={(e) => {
                  e.preventDefault();
                  run(async () => {
                    await api("Bookings", "POST", {
                      eventId: event.id,
                      ticketCount: qty,
                    });
                    go(1);
                    notify("Rezervasiya təsdiq gözləyir");
                  });
                }}
              >
                <label>
                  Bilet sayı
                  <input
                    type="number"
                    required
                    min="1"
                    max="10"
                    value={qty || ""}
                    onChange={(e) => N(Number(e.target.value))}
                  />
                </label>
                <button className="primary" disabled={busy}>
                  Yer ayır · {money(event.price * qty)}
                </button>
              </form>
            )}
          </>
        )}
        {error && <p role="alert">{error}</p>}
      </dialog>
      {msg && <aside role="status">{msg}</aside>}
    </>
  );
}
createRoot(document.getElementById("root")!).render(<App />);
