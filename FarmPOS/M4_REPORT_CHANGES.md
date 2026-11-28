# M4: Report changes (simplified after the lecturer's feedback)

**Feedback:** keep the charts, but make the tables easy to explain.
**Result:** each report now has **one rule you can say in one sentence**.

---

## Stock Report

| Column | Meaning |
|---|---|
| Product | |
| On Hand | Units in stock right now |
| Sold | Units sold in the chosen period, **at the till and on the website** |
| Status | OUT OF STOCK / LOW / OK |

**The rule:** **OUT OF STOCK** = none left. **LOW** = fewer left than we sold in the period, so if the next period sells like this one, we run out. Everything else is **OK**.

*Example:* Eggs have 20 on hand and 35 sold in the last 30 days. 20 < 35, so the status is **LOW** and it's time to reorder.

Chart picker: **Quantity on Hand** (default, lowest first) or **Units Sold**. Bars are coloured by status (green OK, amber LOW, red OUT OF STOCK), and the legend and the Status column say the same thing in words.

## Profit Report (was "Margin by Product Line")

| Column | Meaning |
|---|---|
| Product | |
| Cost | What one unit costs the farm |
| Price | What the customer pays now |
| Sold | Units sold in the period |
| Revenue | What customers actually paid |
| Profit | Revenue − (Cost × Sold) |

Sorted most profitable first. The top 3 are highlighted. Products with no sales are greyed out.

Chart picker: **Profit** (default), **Revenue**, **Units Sold**.

**Why Revenue uses what customers *actually paid*:** prices can now be changed from the website's Manage Products page. Old sales keep the price they were sold at (`SaleItem.SaleItemPrice`), so last month's profit doesn't change when today's price does.

**Demo moment:** switch the chart from *Units Sold* to *Profit*. Different products win, because selling a lot is not the same as earning a lot.

---

## What was removed, and why

Days of Cover, Daily Usage, Reorder Level, Suggested Order Qty, Stock Value, Margin %, Margin per Unit and Contribution % were all removed. Each one needed its own formula explained, and together they hid the decision the report exists for. The two questions are now simply **"what must I reorder?"** and **"what earns the money?"**

## Unchanged

- Charts above the tables
- Click a bar to select its row, and the other way round
- Last 30 days / Last 90 days / This year buttons
- CSV export (always with "." as the decimal point)
- Save Chart as PNG
- Rand formatting

## M4 consistency link

Both reports read `SaleItem`. Since M4, **both the till and the website write SaleItem**. Before M4, the till only wrote `Sale`, so till sales were missing from these reports. The setup script `03_M4_Consistency_Setup.sql` back-fills the old till sales.

---

## Testing (for the PFR testing-strategy section)

The calculation code (`ShapeStockMovement` / `ShapeMarginByProduct`) was run against known figures without a database. **All 15 checks passed.**

| # | Check | Expected | Result |
|---|---|---|---|
| 1 | Stock table columns | ProductID, ProductName, QuantityOnHand, UnitsSold, Status | Pass |
| 2 | Egg Tray: 0 left | OUT OF STOCK | Pass |
| 3 | Sheep: 8 left, 22 sold | LOW | Pass |
| 4 | Lucerne: 40 left, 91 sold | LOW | Pass |
| 5 | Lamb: 1 left, 4 sold | LOW | Pass |
| 6 | Wool: 420 left, 5 sold | OK | Pass |
| 7 | No sales, 25 left | OK | Pass |
| 8 | 10 left, 10 sold (not fewer) | OK | Pass |
| 9 | Profit table columns | ProductID, ProductName, CostPrice, Price, UnitsSold, Revenue, Profit | Pass |
| 10 | Sheep: R44 000 − R1 500 × 22 | R11 000 | Pass |
| 11 | Egg Tray: R4 240 − R50 × 53 | R1 590 | Pass |
| 12 | Price changed mid-period | Uses what customers paid: R1 000 − R600 = R400 | Pass |
| 13 | No sales | Profit 0 | Pass |
| 14 | Sort order | Most profitable first (Sheep) | Pass |
| 15 | Table name kept for Crystal | MarginByProduct | Pass |

**Manual tests in Visual Studio:**

1. Open each report. The chart and table load.
2. Change "Chart shows". The chart re-ranks and the axis title changes.
3. Click a bar. Its row is selected. Click a row. Its bar is outlined.
4. Use the 30/90 days and This year buttons. The report regenerates.
5. Make a sale on the website, then click Generate on the Stock Report. **Sold goes up and On Hand goes down.**
6. Export CSV and open it in Excel. Every number is in its own column.
7. Save Chart as PNG. The file matches the screen.
8. Disconnect the network and click Generate. You get a friendly message, not a crash.
