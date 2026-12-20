import { chromium } from "@playwright/test";
const b = await chromium.launch({ channel: "msedge" });
try {
  const p = await b.newPage();
  p.setDefaultTimeout(4000);
  p.on("pageerror", (e) => console.log(e.message));
  p.on("console", (m) => console.log(m.text().slice(0, 200)));
  await p.goto("http://127.0.0.1:5173");
  await p.waitForTimeout(800);
  console.log((await p.locator("body").innerText()).slice(0, 300));
  await p.waitForSelector(".card, .row + p"); if(await p.locator(".card").count()){
  await p.locator(".card").first().click();
  await p.keyboard.press("Escape");
  } await p.setViewportSize({ width: 390, height: 844 });
  console.log("width", await p.evaluate(() => document.body.scrollWidth));
  await p.locator("header .primary").click();
  await p.getByText("Yeni hesab yarat").click();
  await p.locator("input[name=confirmPassword]").waitFor();
  await p.keyboard.press("Escape");
  await p.locator("input[name=Search]").fill("noresults");
  await p.getByText("Axtar", { exact: true }).click();
  await p.getByText("Nəticə tapılmadı.").waitFor();
  console.log("OK");
} finally {
  await b.close();
}

