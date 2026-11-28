# Rebuilding the two Crystal layouts (M4 simplified reports)

**The project builds and runs without this.** Both reports work on their **Report Data** tab: chart, table, summary line, CSV and PNG export.

In M4 the reports were simplified, so the columns changed. Your M3 `.rpt` files still expect the old columns, such as `DaysCover` and `GrossProfit`. Until you rebuild them, the **Crystal Report (printable)** tab shows *"The Crystal layout was found but could not be loaded."* Rebuilding takes about 5 minutes per report, and **no code changes are needed**.

---

## Why you can't just refresh the old files

A `.rpt` is a binary file that only the Crystal designer inside Visual Studio can edit. Its fields are bound to the old schema. Of the two options, **Database → Verify Database** keeps the old layout but leaves broken fields behind. Recreating the file is quicker and cleaner.

`CrystalSlot.cs` finds the report class **by name**. If you keep the same file names, nothing else needs wiring.

---

## Report 1 — Stock Report

1. In Solution Explorer, right-click `Stock Report.rpt` → **Delete**.
2. Right-click the **FarmPOS** project → **Add** → **New Item…** → **Reporting** → **Crystal Reports**. Name it exactly `Stock Report.rpt`.
3. Choose **Using the Report Wizard** → **Standard** → **OK**.
4. Go to **Create New Connection** → **ADO.NET (XML)** → **File Path** and select `Reports\StockMovement.xsd` → **Finish**.
5. Move the **StockMovement** table across → **Next**. Then move all 5 fields across:

| Field | Shows |
|---|---|
| ProductID | ID |
| ProductName | Product |
| QuantityOnHand | On hand now |
| UnitsSold | Sold in the period (till + website) |
| Status | OK / LOW / OUT OF STOCK |

6. Click **Next** → **Next** → **Finish**.
7. Polish (optional). Set the title to **Stock Report** and the subtitle to *LOW = fewer left than we sold in the period*. Then right-click `Status` → **Format Field** → **Font** → **Color** → the **X-2** button, and paste:

```
if {StockMovement.Status} = "OUT OF STOCK" then crRed
else if {StockMovement.Status} = "LOW" then crMaroon
else crBlack
```

8. Set **Properties** → **Build Action** = **Embedded Resource**. *Don't skip this step.*
9. **Rebuild Solution**, then open the report and check the Crystal tab.

---

## Report 2 — Profit Report

The steps are the same as for Report 1, with these values:

| Step | Value |
|---|---|
| File name | `Margin Report.rpt` (keep the old name so `CrystalSlot` finds it) |
| Schema file | `Reports\MarginByProduct.xsd` |
| Table | `MarginByProduct` |
| Title | Profit by Product |

Fields, in this order:

| Field | Shows |
|---|---|
| ProductID | ID |
| ProductName | Product |
| CostPrice | What one unit costs the farm |
| Price | What the customer pays now |
| UnitsSold | Sold in the period |
| Revenue | What customers actually paid |
| Profit | Revenue − (Cost × Sold) |

Make the **Price**, **Revenue** and **Profit** fields wide enough for Rand amounts. If you see `####`, the field is too narrow.

---

## If something goes wrong

- **The tab says "not added yet".** Check that the file name is exactly `Stock Report.rpt` / `Margin Report.rpt`, then rebuild.
- **"Found but could not be loaded".** The layout is still bound to old field names. Delete the `.rpt` file and redo it against the `.xsd`.
- **Every row is blank.** In step 4 you picked the live database instead of the `.xsd`.

## What to say in the demo

> "The report figures are calculated once in C# and handed to the grid, the chart and Crystal as one table. So the screen and the printout can never disagree."
