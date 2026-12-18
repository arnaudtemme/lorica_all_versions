# LORICA4 audit findings — tracking list

Source: full-project audit (naming/units, logic/unit errors, unsafe code), plus the earlier
read/write robustness work on `Functions/readwrite.cs`. Statuses updated as of the last session.

Legend: **FIXED** = code changed and project builds (0 errors). **OPEN** = proposed, not yet
implemented. **EXPLAINED** = investigated, no code change requested.

## A. Logic errors

| # | Finding | Location | Status |
|---|---------|----------|--------|
| A1 | Deposition used `=` instead of `+=` for sediment in transport at confluences (mass loss) | geomorph.cs:431 | FIXED |
| A2 | SOM/CN/OSL deposited once per texture class (5x) in daily sink branch | geomorph.cs:~676-695 | FIXED (moved out of size loop) |
| A3 | Rain/evap/infil totals double-counted (`+= map; += value;`) | geomorph.cs:741-745, 1408-1410 | OPEN |
| A4 | Outflow test only checked diagonal neighbours and treated row/col 0 as outside | geomorph.cs:649-655 | FIXED (`!((i==0)&&(j==0))`, `<0`/`>=nr`/`>=nc`) |
| A5 | Creep layer-overlap vars never advanced (inter-cell creep dead) | geomorph.cs:4333, 4383, 4536 | OPEN |
| A6 | Tilting no-op due to integer division (`col / nc`) | geomorph.cs:5149-5152 | FIXED (double casts) |
| A7 | Uplift compared `lift_location` (user row/col number) to mode constants and ignored `lift_type`; UI never set lift_type 3 (copy-paste used row_more_than twice) | geomorph.cs calculate_uplift, LORICA_main.cs:6612-6615 | FIXED (branch on lift_type 0-3 with row/col </>; radio_lift_col_more_than now sets type 3) |
| A8 | Blocks rolled uphill (sign inverted in all 8 branches); `Blocklist.Remove` inside foreach; `X_col == nr` typo | blocks.cs:170-290 | FIXED (directions flipped, in-loop Removes deleted, off-domain handled by loop-top bounds check) |
| A9 | Treefall angle converted twice (Atan result treated as degrees) | geomorph.cs:4692, 4859 | FIXED (`dh_rad = dh_deg`) |
| A10 | Treefall young SOM deposited into old_SOM_kg | geomorph.cs:4894-4895 | FIXED (`tree_fall_om[1]` -> young_SOM_kg) |
| A11 | Timeseries wrong slots: bioturbation mass -> order[19] (should be 27); fine eluviated -> order[25] (should be 26) | soil.cs:1486, 2331 | FIXED |
| A12 | OSL erosion writes layer-1 survivors into layer 0 | geochron.cs:369, 403 | OPEN |
| A13 | Shared `local_soil_depth_m` written inside run_cellwise lambda; last layer skipped | initialise_update.cs:1521-1524 | OPEN |
| A14 | Landslide percentage integer division (always 0) | geomorph.cs:3227-3229 | FIXED (100.0 * ...) |

## B. Unit errors

| # | Finding | Location | Status |
|---|---------|----------|--------|
| B1 | cum_BD accumulated in kg/m2 but consumed as kg/cm2 (10^4 off) | geochron.cs:273 | OPEN |
| B2 | Litter input kg/m2 added to per-cell kg (missing dx*dx) | soil.cs:1997-1998 | OPEN |
| B3 | Wet-cell threshold: waterflow_m3 * dx*dx (m3 * m2) | geomorph.cs:755, 1417 | OPEN |
| B4 | ICBM humification Exp(+depth/...) grows with depth | soil.cs:2067, 2130 | OPEN |
| B5 | Creep flux unexplained `* slope * 100` | geomorph.cs:3857, 4217 | OPEN |
| B6 | aspect = 270 without pi/180 conversion | hydro.cs:1117 | OPEN |

## C. Unsafe / crash-prone code

| # | Finding | Location | Status |
|---|---------|----------|--------|
| C1 | ~90 unguarded Convert.ToDouble on landuse textboxes | initialise_update.cs:558-646 | FIXED (all 80 sites -> ui_double helper, flags input_data_error + MessageBox) |
| C2 | Unguarded soil-specifier parses | initialise_update.cs:840-853, 1008-1021 | FIXED (ui_double + particle-size>0 and fraction-sum checks, both duplicated blocks) |
| C3 | cell row/col parsed and used as array index, no bounds check | initialise_update.cs:1519-1521, geomorph.cs:1472-1476 | FIXED (parsed once at startup into ts_cell_*/ts_soil_cell_* fields; use sites bounds-checked) |
| C4 | rand.Next inside Parallel.For body (not via rand_lock) | soil.cs:1622, 1646, 1822, 1846 | FIXED (rand_next; OrderBy shuffle -> Fisher-Yates with rand_next) |
| C5 | aridity_vegetation dereferenced without null check in treefall | geomorph.cs:4641 | FIXED (null guard added) |
| C6 | Parses inside timestep loop (t_intervene, Box_years_output, calibration) | LORICA_main.cs:6912, 7145-7153, 7556; readwrite.cs:1358 | FIXED (cached years_between_outputs / ts_* fields parsed once at startup; calibration calls use ui_double; ui_int for t_intervene) |
| C7 | Unguarded parses in run path (latitude, daily_n, rain intensity, root coh, bt depth, ct_*) | hydro.cs:35, 400; geomorph.cs:1566, 1660, 2777, 4331; soil.cs:2340; initialise_update.cs:1531 | FIXED (ui_double/ui_int at all sites; soil-thicker threshold cached as ts_soil_thicker_threshold) |
| C8 | 6 empty `catch { }`; ~15 catches that only Debug.WriteLine on stateful model steps | soil.cs:318, geomorph.cs:3090, debugging.cs:461, others | FIXED (no empty catches left except 2 deliberate temp-file cleanup ones; all catches now log ex.Message) |
| C9 | StreamReader not disposed (no using) | calibrate.cs:561, readwrite.cs makerecords/makedailyrecords/dtm_file/read_double/read_integer/read_record | FIXED (all wrapped in using blocks) |
| C10 | Convert.ToInt32(1/P) overflow; Take(negative) throws | geochron.cs:170, 324-330 | FIXED (clamped to [1, int.MaxValue]; ind_start/ind_end clamped to array bounds) |
| C11 | maxruns int overflow in calibration | calibrate.cs:31 | FIXED (computed in double, clamped to int.MaxValue with input_data_error) |

## D. Naming / units-in-names (renames are invasive; do last)

Unit-suffix lies: `erodibility_value_m` (K coefficient), `volume_eroded_m`/`volume_deposited_m`
(thickness not volume), `ngrains_kgsand_m2` (per kg), `tan_friction_angle` (holds tan),
`bulkdensity` (ambiguous unit). Fragmented names: soil depth x6 spellings, creep x3,
sediment export in m and kg, `metBe10`/`met10Be`/`met_10Be`, time fields lack `_yr`,
`dailyP`/`dailyD`/`dailyT_*` textboxes hold filenames, `latitude_min` is a Label parsed as number,
`snow_threshold_textbox` vs config `snowmelt_threshold`. Dead fields `nrrrr`/`ncccc`/`save_interval2`;
two nodata sentinels; swapped `soil_cell`/`soil_col` XML keys. Status: OPEN (proposed).

## E. Read/write parameter utilities (earlier session)

Config XML reader/writer hardened in `Functions/readwrite.cs`: commit-on-success cfgname,
per-key missing report, numeric validation (empty = unset, no warning; invalid dropped with
section-grouped warnings), apply phase try/catch, root/duplicate-section warnings,
atomic temp-file save via XmlWriter.Create with try/catch/finally. Status: FIXED, builds clean.

## A7 notes (what the interface actually provides)

Uplift UI (LORICA_main.cs:6592-6619): radio buttons set `lift_type` 0-3
(`radio_lift_row_less_than`, `radio_lift_row_more_than`, `radio_lift_col_less_than`, and — copy-paste
bug — `radio_lift_row_more_than` again for type 3, so `radio_lift_col_more_than` is never read);
textboxes `text_lift_row_less` / `text_lift_row_more` / `text_lift_col_less` / `text_lift_col_more`
are parsed into `lift_location` (an actual row/col NUMBER); `Uplift_rate_textbox` -> `lift_intensity`.
`calculate_uplift` (geomorph.cs:5168-5176) ignores `lift_type` and tests
`lift_location == 0..3 && row > lift_location`, so uplift applies only if the user happens to type
0-3 in the threshold box, and col-based modes never work. Intended logic: type 0 -> `row < lift_location`,
1 -> `row > lift_location`, 2 -> `col < lift_location`, 3 -> `col > lift_location`.
Tilting UI: `radio_tilt_col_zero/row_zero/col_max/row_max` -> `tilt_location` 0-3 (which edge is low),
`Tilting_rate_textbox` -> `tilt_intensity`; after A6 the gradient runs 0 at the low edge to
`tilt_intensity` at the far edge.
