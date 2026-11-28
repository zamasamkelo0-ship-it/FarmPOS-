# M4: Website ↔ FES consistency, what changed and how to demo it

**The mentor's M4 ask:** *a change made in one place shows everywhere.* A web order updates SQL and the FES. A till sale updates SQL and the website. An inventory change shows on both.

**How it works, in one sentence for the presentation:**
> "There is one database, and both systems read it live and write the same rows, so there is nothing to synchronise."

```
   Website (ASP.NET)  ─┐                       ┌─  FES (WinForms)
   Shop / Checkout     │                       │   Place Order
   My Profile/Orders   ├──►  SQL Server ist3bz ◄┤   Customer Info
   Admin pages         │   Product · Sale ·     │   Inventory
                       │   SaleItem · Customer ·│   Stock & Profit reports
                       │   Inventory · Supplier │
```

---

## 1. One-time setup (10 minutes, before the demo)

1. **SSMS:** run `_SETUP/03_M4_Consistency_Setup.sql` against ist3bz. Every line of the check table at the end should say **OK**.
   - It creates the **Online Store** staff record that web orders are stamped with.
   - It back-fills `SaleItem` for old till sales, so they show in the reports and in My Orders.
2. **Visual Studio, website:** open `RobynSunriseWeb - M4 Sync\RobynSunriseWeb.sln` → **Rebuild**.
   - New files are already in the `.csproj`: `Code\Db.cs`, `Code\CustomerService.cs`, `Code\OrderService.cs` and `Admin\ManageProducts.aspx`.
   - If VS says *"the name 'xyz' does not exist"*, right-click that `.aspx` → **Convert to Web Application**.
3. **Visual Studio, FES:** open `FarmPOS - M4 Sync\FarmPOS M4 Sync.sln` → **Rebuild**.
   - Then rebuild the two `.rpt` files (`_ADD_CRYSTAL_REPORTS.md`, about 5 minutes each).
4. **SSMS (pay on collection):** run `_SETUP/04_M4_Online_Order_Status.sql`. It adds the order status to the Sale table (see section 6). Both checks should say **OK**. *Run it before using the new website build, otherwise checkout fails with "Invalid column name OrderStatus".*
5. **Admin account:** if your manager login was registered before M4, open **My Profile** once and save. This creates its Customer row. Only needed if you want to shop with that login.
6. **SSMS (sample history, optional):** run `_SETUP/05_M4_Sample_Sales_History.sql` so the Sales Analysis graphs have 6 months of data (about 150 orders, till and web). Stock is not changed, and the REMOVE block at the bottom deletes all of it again.

---

## 2. What changed

### Front-end system (FarmPOS - M4 Sync)

| Screen | Change | Why it matters for consistency |
|---|---|---|
| **Place Order** (Form4) | Stock is reduced **inside SQL**: `QuantityOnHand = QuantityOnHand - @sold … WHERE QuantityOnHand >= @sold AND Price = @price` | The old code wrote back a number read when the screen opened. A web order made in between was **overwritten** (stock came back). Now it can't be. |
| | Writes **Sale + SaleItem** in one transaction | Till sales were missing from the reports and from the customer's My Orders. Now both systems write identical rows. |
| | New **Refresh / New Sale** button | Reloads stock and prices, so web orders and price changes appear. Keeps the selected customer. |
| | If stock or price changed since the screen loaded, nothing is saved and a clear message appears | Instead of silently failing (the old `catch` only wrote to the console). |
| | Confirm Payment disables after saving | Stops the same sale being saved twice. |
| | Uses the App.config connection string | Removed three different hard-coded strings with passwords. |
| | Only *Enter Quantity* is editable in the grid | Price and stock can't be typed over at the till. |
| **Inventory** (Form5) | Update Inventory adds or subtracts inside SQL; new **Refresh** button | Same reason as Place Order. Web changes appear after Refresh. |
| | Search now filters the list instead of replacing it | Before, an update after a search **didn't save**. |
| **Customer Info** (Form3) | New **Refresh** button | Customers who register on the website appear. |
| **Main menu** (Form1) | Unknown roles (e.g. `Online`) get no screens | The Online Store record can't be used to log in to anything. |
| **Reports** | Simplified (see `M4_REPORT_CHANGES.md`) and fed by SaleItem from **both** channels | Web orders show in the Stock and Profit reports. |

### Website (RobynSunriseWeb - M4 Sync)

| Page | Before (M3) | Now (M4) |
|---|---|---|
| Shop / Our Produce | Hard-coded list of 9 products | **Live Product table**, the same stock the till sees |
| Cart | Session only, R150 delivery fee | Re-checked against the database every time it's opened. Price changes and stock sold at the till are applied, **and the customer is told**. No delivery fee, to match the FES and the Sale table. |
| Confirm Order | Went to a receipt, nothing saved | Writes **Sale + SaleItem** and reduces stock in one transaction, with the same SQL as the FES. If someone just bought the last one at the till, the order is cancelled cleanly and the cart refreshed. |
| Order Confirmation | Fake reference | Real Sale ID(s) |
| Register | Email + password | Plus name, phone and address. Creates the **Customer** row, or **links** to the existing one if staff already captured that email at the farm. |
| My Profile | Mock | Edits your own Customer row. Staff see the change on the FES. |
| My Orders | Mock | Real history, **website and till**, with a "Bought via" badge |
| Admin → Dashboard | Mock tiles | Live: today's sales split **website / till**, revenue, low stock (same rule as the FES report), latest 10 sales from both channels |
| Admin → **Manage Products** | *(new)* | Change price and cost, add or remove stock, add a product. Uses the same table as the till. |
| Admin → Manage Inventory | Mock, showing *products* | The real **Inventory** table (farm supplies), with +/− and add item. Same SQL as FES Form5. |
| Admin → Manage Customers | Mock | Search, edit, see each customer's transactions from both channels, and whether they have a web login |
| Admin → Manage Suppliers | Mock | Live list + add supplier |
| Every change | — | Shows a green confirmation or a red error message |

---

## 3. The demo script (about 4 minutes)

Have the **FES** and the **website** side by side. Log in to the website as a customer in one browser and as Admin in a private window.

**A. Website order → FES** *(the mentor's first example)*
1. FES → Place Order: note **Lucerne = 40** on hand.
2. Website (customer) → Shop → add **3 Lucerne** → Cart → Confirm. Read out the Sale ID on the confirmation page.
3. FES → click **Refresh / New Sale**. Lucerne is now **37**.
4. FES → Stock Report → Generate. Lucerne's **Sold** went up by 3.
5. *Optional:* SSMS → `SELECT TOP 1 * FROM SaleItem ORDER BY SaleID DESC` → the row is there.

**B. Till sale → website** *(the second example)*
1. FES → Customer Info → select the **same customer** → Place Order → sell 2 Egg Trays.
2. Website (customer) → My Orders → **Refresh**. The till sale appears, marked **Farm till**.
3. Website (Admin) → Dashboard → **Refresh**. *Sales today* shows website 1 / till 1.

**C. Inventory change → everywhere**
1. Website (Admin) → Manage Inventory → Chicken feed **+10**. The green message shows the new total.
2. FES → Inventory → **Refresh**. It shows the same number.
3. Do it the other way: FES **−5** → website **Refresh**.

**D. Price change**
1. Website (Admin) → Manage Products → change the Egg Tray price → Save.
2. FES Place Order is still open with the old price → try to sell an Egg Tray. You get the message *"changed since this screen was loaded … click Refresh"*. Click **Refresh / New Sale** and the new price appears.
3. Point out: **last month's profit in the Profit Report did not change**, because old sales keep the price they were sold at.

**F. Pay on collection** *(the mentor's M4 feedback)*
1. Website (customer) → order 2 Egg Trays, choose **Collect from the farm** + **Cash on collection** → Confirm. The slip shows **Status: Awaiting payment** and the reference (e.g. RS-3030). Click **Print Order Slip**.
2. FES (Administrator) → the menu shows **Online Orders (1)** → open it. The order is listed in amber.
3. "The customer arrives with the slip": type the reference → **Search** → select it → payment **Cash** → **Confirm Payment & Collection**.
4. The order turns green (**Paid**, with who confirmed it and when). Website → My Orders → **Refresh**: it says **Paid**.
5. Show the Profit Report: the eggs count as revenue only *now*. The Stock report counted them from the moment they were reserved.
6. *Cancel:* place another order, then on Online Orders click **Cancel Order** → the stock goes back up on the till and the website, and the order shows **Cancelled**.

**E. The race (if asked "what if both sell the last one?")**
1. Set a product to 1 in stock (Manage Products).
2. Put it in the web cart **and** on the FES grid.
3. Confirm on the FES first. Then Confirm on the website: the order is refused with a clear message, and the cart drops the item. **Stock never goes below 0.**

---

## 4. Points to make (marks)

- **One source of truth.** No copies, no sync job. Every screen reads the live tables.
- **Writes are atomic.** Stock is checked and reduced in one SQL statement, inside a transaction with the Sale and SaleItem inserts. Either everything is saved or nothing is.
- **Same rules in both systems.** The same UPDATE statement, the same LOW-stock rule and the same SaleItem rows.
- **Nothing changes silently.** If the other system changed something, the user is told what and why.
- **Security** (§5.5):
  - Every query is parameterised.
  - The website never stores passwords in `Customer` (Identity hashes them).
  - The Online Store staff record can't log in.
  - Admin pages are protected by `/Admin/Web.config`, not just a hidden menu.
  - Product names from the database are HTML-encoded on the page.
- **Refresh buttons, not auto-refresh.** This was a deliberate choice: the user controls when the screen changes, so a cashier mid-sale never has the grid jump under them.

## 5. Known limits (say them before a marker does)

- The FES and website show changes **after Refresh**, not instantly. This is by design (see above).
- Old till sales didn't record a quantity. The setup script derives it from the line total, so the money is exact and the quantity may be an estimate.
- One Sale row per product line. This keeps the M2 Sale design rather than changing the ERD. The website's order reference is the first Sale ID.
- Email confirmation is switched off (the template default). That means anyone who registers with an email that staff already captured is linked to that customer record. In production, turn on email confirmation before linking.
- Deleting customers is not offered on the web. A customer with sales can't be removed without breaking their Sale rows.

---

## 6. Pay on collection — added after the mentor meeting

**The problem the mentor raised:** a website order was saved as a finished sale the moment the customer clicked Confirm, even when they would only pay at the farm.

**What it does now:**

| Step | Where | What happens in the database |
|---|---|---|
| Customer confirms the order | Website | Sale + SaleItem rows saved with **OrderStatus = 'Awaiting payment'** and one **OrderRef** (e.g. RS-3030). Stock is **reserved** (taken off the shelf) so the till can't sell the same items. |
| Customer collects and pays | FES → **Online Orders** | Staff confirm payment: **OrderStatus = 'Paid'**, the actual payment method, **ConfirmedByStaffID** and **ConfirmedDate** are saved. |
| Customer never comes | FES → **Online Orders** → Cancel | Stock is put back; **OrderStatus = 'Cancelled'**. |
| Till sale | FES → Place Order | Paid on the spot, so saved as **'Paid'** straight away (the column default). |

**Where the status shows:** website My Orders, the order slip, Admin Dashboard ("Web orders awaiting payment" tile and a Status column), Admin Manage Customers, and the FES menu caption **Online Orders (n)**.

**Reports:** Stock counts Paid + Awaiting (the items are gone from the shelf). Profit, the Customer Sales report and the Product report count **Paid only** (money actually received). Cancelled counts nowhere.

**ERD change (mention in the PFR):** four new columns on **Sale** — `OrderStatus`, `OrderRef`, `ConfirmedByStaffID`, `ConfirmedDate`. The M4 brief (p.3) allows minor ERD changes for web processing; update the ERD diagram.

**Safety:** confirming is one checked UPDATE (`… WHERE OrderStatus = 'Awaiting payment'`), and cancelling locks the order first, so two staff members can never confirm or cancel (and restock) the same order twice.

## 7. Also added: Help, delete, website reports

- **Help** (public, in the top menu): FAQ plus a "Farm Assistant" chatbot that answers typed questions instantly in the browser.
- **Delete** (Admin pages, each with a "are you sure?" prompt and a confirmation message):
  - Product — only if it has never been sold (otherwise: set stock to 0).
  - Inventory item.
  - Supplier — only if no inventory items still come from them.
  - Customer — only if they have no transactions.
- **Reports** (Admin → Reports): the Stock and Profit reports on the web, with the same SQL and rules as the FES, 30/90 days / This year buttons, bars and a Print button.

---

## 8. Lecturer feedback round 2: receipt, more BI, a Reports section, search

| Ask | What was built | Where |
|---|---|---|
| Receipt when an online order is finished | After **Confirm Payment & Collection** a till-style receipt opens in print preview (same look as the Place Order slip): order ref, customer, items, total, VAT, how it was paid, who took payment and when. **Print Receipt** reprints it for any Paid order. Everything on it is read back from the database. | FES → Online Orders |
| Reports in their own section | The four report menu items are replaced by one **Reports** item (Manager only). It opens the **Reports Centre** with a tile per report: Sales Analysis (new), Stock & Reorder, Profit, Product Sales, Customer Sales. Each report's Back button returns to the Reports Centre. | FES → Reports |
| More BI graphs, FES **and** website | **Sales Analysis**: 4 totals (paid revenue, profit, website share, orders) and 5 graphs, all redrawn for the chosen period (Last 30 / 90 days, This year, or any dates): **1** Website vs till sales over time (2 lines) · **2** Revenue & profit per month (2 lines) · **3** How customers pay (doughnut) · **4** Top 5 customers (bars) · **5** Busiest days of the week (bars, busiest highlighted). Hover for exact values. | FES → Reports → Sales Analysis; Website → Admin → Reports (top of page) |
| Search on the produce page (mentor) | Search box + category filter + Clear on the public **Our Produce** page. Searches name, description and category ("feed" finds Lucerne); Enter runs it; says "Showing 3 of 12 products"; a friendly message when nothing matches. `Products.aspx?q=eggs` opens with a search already run. | Website → Our Produce |

**Same figures in both systems:** the FES `SalesAnalysisData.cs` and the website `Code/SalesAnalysisService.cs` contain the same SQL. Rules: money = **Paid** sales only; cancelled never counts; profit = (price sold at − current cost price) × quantity; a sale is "Website" when it was recorded under the Online Store staff record. Graph 5 counts orders that were not cancelled (one web order reference, or one customer's till sale at one minute).

**Graph library:** FES uses the built-in MS Chart control (already referenced for the M3 reports). The website uses Chart.js 4.4.1, saved locally in `Scripts/chart.umd.js` (MIT licence), so the page does not depend on an outside CDN. Customer names are JavaScript-encoded before they go into the page (XSS defence).

**Demo (2 minutes):**
1. FES as **Manager** → **Reports** → **Sales Analysis** → click **This year**. Point at graph 1: the website line climbs over time.
2. Website as **Admin** → Admin → **Reports** → **This year**: the same totals and graphs.
3. Place a web order, confirm it on FES Online Orders → the **receipt** opens. Back in Sales Analysis, click **Show**: revenue went up by that amount.
4. Website (logged out) → **Our Produce** → type `eggs` → Enter.
