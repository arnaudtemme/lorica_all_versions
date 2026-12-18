using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LORICA4
{
    public partial class Mother_form
    {
        void minimaps(int row, int col)
        {
            int lowerrow, upperrow, lowercol, uppercol, disrow, discol;
            lowerrow = row - 4; if (lowerrow < 0) { lowerrow = 0; }
            upperrow = row + 4; if (upperrow > nr - 1) { upperrow = nr - 1; }
            lowercol = col - 4; if (lowercol < 0) { lowercol = 0; }
            uppercol = col + 4; if (uppercol > nc - 1) { uppercol = nc - 1; }
            string mess;

            // dtm
            Debug.Write(" \n"); Debug.Write("      DEM");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                //Qs = {0:F8}", tomsedi * dx * dx
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D8}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:F6}", dtm[disrow, discol]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D8}", (disrow + 1)); Debug.Write(mess); }
            }
            /*
            //water flow
            Debug.Write(" \n"); Debug.Write("      Q");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                //Qs = {0:F8}", tomsedi * dx * dx
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D8}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:F6}", OFy_m[disrow, discol,0]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D8}", (disrow + 1)); Debug.Write(mess); }
            }

            Debug.Write(" \n"); Debug.Write("SedI_TRA_kg");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D10}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:F8}", sediment_in_transport_kg[disrow, discol, 0]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D10}", (disrow + 1)); Debug.Write(mess); }
            } */
            /*
            Debug.Write(" \n"); Debug.Write("fillheightA_m    ");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D10}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:F8}", dtmfill_A[disrow, discol]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D10}", (disrow + 1)); Debug.Write(mess); }
            }

            Debug.Write(" \n"); Debug.Write("dz_ero_m    ");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D10}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:F8}", dz_ero_m[disrow, discol]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D10}", (disrow + 1)); Debug.Write(mess); }
            }

            Debug.Write(" \n"); Debug.Write(" DEPRESSION");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D10}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:D10}", depression[disrow, discol]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D10}", (disrow + 1)); Debug.Write(mess); }
            }

            Debug.Write(" \n"); Debug.Write("    status");
            for (discol = lowercol; discol < (uppercol + 1); discol++)
            {
                mess = String.Format("  {0:D10}", discol); Debug.Write(mess);
            }
            Debug.Write(" \n"); mess = String.Format(" {0:D10}", lowerrow); Debug.Write(mess);
            for (disrow = lowerrow; disrow < (upperrow + 1); disrow++)
            {
                for (discol = lowercol; discol < (uppercol + 1); discol++)
                {
                    mess = String.Format("  {0:D10}", status_map[disrow, discol]); Debug.Write(mess);
                }
                Debug.Write(" \n"); if ((disrow + 1) <= upperrow) { mess = String.Format(" {0:D10}", (disrow + 1)); Debug.Write(mess); }
            }
            */

        }

        private void displaysoil(int row, int col)
        {

            int layer; double cumthick = 0; double depth = 0, z_layer = dtm[row, col];
            //  if (t == 0) { Debug.WriteLine("digitally augering and analysing at row " + row + " col " + col); }//header
            Debug.WriteLine("row col t nlayer cumth(m)  thick(m)  depth(m) z(m) coarse(kg) sand(kg)   silt(kg)   clay(kg)   fine(kg)   YOM(kg)    OOM(kg)   YOM/OOM   w%coarse   w%sand   w%silt   w%clay   w%fineclay BD");

            for (layer = 0; layer < max_soil_layers; layer++) // only the top layer
            {
                //if (layerthickness_m[row, col, layer] > 0)
                //{
                cumthick += layerthickness_m[row, col, layer];
                depth -= layerthickness_m[row, col, layer] / 2;
                double totalweight = texture_kg[row, col, layer, 0] + texture_kg[row, col, layer, 1] + texture_kg[row, col, layer, 2] + texture_kg[row, col, layer, 3] + texture_kg[row, col, layer, 4] + young_SOM_kg[row, col, layer] + old_SOM_kg[row, col, layer];
                try { Debug.WriteLine(row + " " + col + " " + t + " " + layer + " " + cumthick + " " + layerthickness_m[row, col, layer] + " " + depth + " " + z_layer + " " + texture_kg[row, col, layer, 0] + " " + texture_kg[row, col, layer, 1] + " " + texture_kg[row, col, layer, 2] + " " + texture_kg[row, col, layer, 3] + " " + texture_kg[row, col, layer, 4] + " " + young_SOM_kg[row, col, layer] + " " + old_SOM_kg[row, col, layer] + " " + young_SOM_kg[row, col, layer] / old_SOM_kg[row, col, layer] + " " + texture_kg[row, col, layer, 0] / totalweight + " " + texture_kg[row, col, layer, 1] / totalweight + " " + texture_kg[row, col, layer, 2] / totalweight + " " + texture_kg[row, col, layer, 3] / totalweight + " " + texture_kg[row, col, layer, 4] / totalweight + " " + bulkdensity[row, col, layer]); }
                catch (Exception ex) { Debug.WriteLine("Cannot write soilprofile" + ": " + ex.Message); }
                depth -= layerthickness_m[row, col, layer] / 2;
                z_layer -= layerthickness_m[row, col, layer];
                //}
            }

            /*if (t < end_time )
            {

                for (layer = 0; layer < max_soil_layers; layer++) // all layers
                {
                    if (layerthickness_m[row, col, layer] > 0)
                    {

                        cumthick += layerthickness_m[row, col, layer];
                        double totalweight = texture_kg[row, col, layer, 0] + texture_kg[row, col, layer, 1] + texture_kg[row, col, layer, 2] + texture_kg[row, col, layer, 3] + texture_kg[row, col, layer, 4] + young_SOM_kg[row, col, layer] + old_SOM_kg[row, col, layer];
                        try { Debug.WriteLine(t + " " + cumthick + " " + layerthickness_m[row, col, layer] + " " + texture_kg[row, col, layer, 0] + " " + texture_kg[row, col, layer, 1] + " " + texture_kg[row, col, layer, 2] + " " + texture_kg[row, col, layer, 3] + " " + texture_kg[row, col, layer, 4] + " " + young_SOM_kg[row, col, layer] + " " + old_SOM_kg[row, col, layer] + " " + young_SOM_kg[row, col, layer] / old_SOM_kg[row, col, layer] + " " + (texture_kg[row, col, layer, 3] + texture_kg[row, col, layer, 4]) / totalweight + " " + texture_kg[row, col, layer, 2] / totalweight + " " + texture_kg[row, col, layer, 1] / totalweight); }
                        catch (Exception ex) { Debug.WriteLine("Cannot write soilprofile" + ": " + ex.Message); }
                    }
                }
            }*/
            //Debug.WriteLine("");
        }

        bool check_negative_weight(int row, int col)
        {
            bool check = false;
            for (int layer1 = 0; layer1 < max_soil_layers; layer1++)
            {
                for (int tex = 0; tex < 5; tex++)
                {
                    if (texture_kg[row, col, layer1, tex] < 0)
                    {
                        check = true;
                    }
                }
            }
            return (check);
        }

        // Kahan compensated summation: keeps ~1e-15 relative accuracy at double speed
        double total_soil_mass_kg_double(int rowmass, int colmass)
        {
            double tot_mass = 0, comp = 0;
            for (int lay = 0; lay < max_soil_layers; lay++)
            {
                for (int ii = 0; ii < n_texture_classes; ii++)
                {
                    double y = texture_kg[rowmass, colmass, lay, ii] - comp;
                    double t = tot_mass + y;
                    comp = (t - tot_mass) - y;
                    tot_mass = t;
                }
                double y1 = old_SOM_kg[rowmass, colmass, lay] - comp;
                double t1 = tot_mass + y1;
                comp = (t1 - tot_mass) - y1;
                tot_mass = t1;
                double y2 = young_SOM_kg[rowmass, colmass, lay] - comp;
                double t2 = tot_mass + y2;
                comp = (t2 - tot_mass) - y2;
                tot_mass = t2;
            }

            return (tot_mass);
        }

        double total_layer_mass_kg(int rowmass, int colmass, int laymass)
        {
            double tot_mass = 0;

            for (int ii = 0; ii < 5; ii++)
            {
                tot_mass += texture_kg[rowmass, colmass, laymass, ii];
            }
            tot_mass += old_SOM_kg[rowmass, colmass, laymass];
            tot_mass += young_SOM_kg[rowmass, colmass, laymass];

            return (tot_mass);
        }

        double total_layer_fine_earth_mass_kg(int rowmass, int colmass, int laymass)
        {
            double tot_mass = 0;

            for (int ii = 1; ii < 5; ii++)
            {
                tot_mass += texture_kg[rowmass, colmass, laymass, ii];

            }
            tot_mass += old_SOM_kg[rowmass, colmass, laymass];
            tot_mass += young_SOM_kg[rowmass, colmass, laymass];

            return (tot_mass);
        }

        double total_layer_mineral_earth_mass_kg(int rowmass, int colmass, int laymass) //MMS
        {
            double tot_mass = 0;

            for (int ii = 0; ii < 5; ii++)
            {
                tot_mass += texture_kg[rowmass, colmass, laymass, ii];
            }
            //tot_mass += old_SOM_kg[rowmass, colmass, laymass];
            //tot_mass += young_SOM_kg[rowmass, colmass, laymass];

            return (tot_mass);
        }

        double total_layer_fine_earth_om_mass_kg(int rowmass, int colmass, int laymass) //MMS
        {
            double tot_mass = 0;

            for (int ii = 1; ii < 5; ii++)
            {
                tot_mass += texture_kg[rowmass, colmass, laymass, ii];
            }
            tot_mass += old_SOM_kg[rowmass, colmass, laymass];
            tot_mass += young_SOM_kg[rowmass, colmass, laymass];

            return (tot_mass);
        }

        bool findnegativetexture()
        {
            bool neg = false;

            try
            {
                for (int row = 0; row < nr; row++)
                {
                    for (int col = 0; col < nc; col++)
                    {
                        for (int lay = 0; lay < max_soil_layers; lay++)
                        {
                            for (int tex = 0; tex < n_texture_classes; tex++)
                            {
                                if (texture_kg[row, col, lay, tex] < 0) { neg = true; }
                            }
                        }
                    }
                }
            }
            catch
            {
                Debug.WriteLine("err_nt2");

            }

            return neg;
        }

        double total_mass_in_transport()
        {
            double tot_mass = 0;
            for (int rowmass = 0; rowmass < nr; rowmass++)
            {
                for (int colmass = 0; colmass < nc; colmass++)
                {
                    for (ii = 0; ii < 5; ii++)
                    {
                        tot_mass += sediment_in_transport_kg[rowmass, colmass, ii];
                    }

                    tot_mass += old_SOM_in_transport_kg[rowmass, colmass];
                    tot_mass += young_SOM_in_transport_kg[rowmass, colmass];
                }
            }
            return (tot_mass);
        }

        double mass_in_transport_row_col(int row1, int col1)
        {
            double tot_mass = 0;
            for (ii = 0; ii < 5; ii++)
            {
                tot_mass += sediment_in_transport_kg[row1, col1, ii];
            }

            tot_mass += old_SOM_in_transport_kg[row1, col1];
            tot_mass += young_SOM_in_transport_kg[row1, col1];

            return (tot_mass);
        }

        // Kahan compensated summation: keeps ~1e-15 relative accuracy at double speed
        double total_catchment_mass_double()
        {
            double tot_mass = 0, comp = 0;
            for (int rowmass = 0; rowmass < nr; rowmass++)
            {
                for (int colmass = 0; colmass < nc; colmass++)
                {
                    for (int lay = 0; lay < max_soil_layers; lay++)
                    {
                        for (ii = 0; ii < 5; ii++)
                        {
                            double y = texture_kg[rowmass, colmass, lay, ii] - comp;
                            double t = tot_mass + y;
                            comp = (t - tot_mass) - y;
                            tot_mass = t;
                        }
                        double y1 = old_SOM_kg[rowmass, colmass, lay] - comp;
                        double t1 = tot_mass + y1;
                        comp = (t1 - tot_mass) - y1;
                        tot_mass = t1;
                        double y2 = young_SOM_kg[rowmass, colmass, lay] - comp;
                        double t2 = tot_mass + y2;
                        comp = (t2 - tot_mass) - y2;
                        tot_mass = t2;
                    }
                }
            }
            return (tot_mass);
        }

        double total_catchment_elevation()
        {
            double tot_elev = 0;
            for (int rowmass = 0; rowmass < nr; rowmass++)
            {
                for (int colmass = 0; colmass < nc; colmass++)
                {
                    if (dtm[rowmass, colmass] != nodata_value)
                    {
                        tot_elev += dtm[rowmass, colmass];
                    }

                }
            }

            return (tot_elev);
        }

        double total_soil_thickness(int rowthick, int colthick)
        {
            update_all_layer_thicknesses(rowthick, colthick);
            double tot_thick = 0;
            for (int lay = 0; lay < max_soil_layers; lay++)
            {
                tot_thick += layerthickness_m[rowthick, colthick, lay];
            }
            return (tot_thick);
        }

        // Divides without ever producing a silent NaN/Inf: returns nodata_value and logs when the
        // denominator is zero/NaN/Inf or the result is NaN/Inf, so poisoned values are visible at the source
        double SafeDiv(double numerator, double denominator, string tag)
        {
            if (denominator == 0 || double.IsNaN(denominator) || double.IsInfinity(denominator))
            {
                Debug.WriteLine("SafeDiv: zero/NaN/Inf denominator at " + tag);
                return nodata_value;
            }
            double result = numerator / denominator;
            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                Debug.WriteLine("SafeDiv: NaN/Inf result at " + tag);
                return nodata_value;
            }
            return result;
        }

        // Estimates the RAM needed for the main model arrays at the current nr/nc/soil layers and warns
        // the user with a MessageBox if that approaches the available physical memory.
        // Called right after the DEM header (nr, nc, dx) has been read.
        void check_memory_estimate()
        {
            int layers = max_soil_layers;
            if (layers <= 0)
            {
                try { layers = int.Parse(textbox_max_soil_layers.Text); }
                catch { layers = 10; }
            }
            if (layers <= 0) { layers = 10; }

            double cells = (double)nr * (double)nc;
            // big 3D/4D arrays in bytes: texture_kg is 4D, layerthickness/young_SOM/old_SOM/bulkdensity are 3D
            double bytes_3d4d = cells * layers * (n_texture_classes + 4) * 8.0;
            // plus roughly two dozen 2D double/int arrays
            double bytes_2d = cells * 24 * 8.0;
            double bytes_extra = 0;
            if (CN_checkbox.Checked) { bytes_extra += cells * layers * n_cosmo * 8.0; }
            if (OSL_checkbox.Checked) { bytes_extra += cells * layers * 3 * 4.0 * 8.0; } // jagged int arrays, rough
            double estimate_gb = (bytes_3d4d + bytes_2d + bytes_extra) / 1e9;

            MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
            mem.dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (GlobalMemoryStatusEx(ref mem))
            {
                double avail_gb = mem.ullAvailPhys / 1e9;
                Debug.WriteLine("memory estimate: model arrays need ~" + estimate_gb.ToString("F1") + " GB, available RAM " + avail_gb.ToString("F1") + " GB");
                if (estimate_gb > avail_gb)
                {
                    MessageBox.Show("CRITICAL: this DEM (" + nr + " x " + nc + " cells, " + layers + " soil layers) needs roughly " + estimate_gb.ToString("F1") + " GB of RAM for the model arrays alone, but only about " + avail_gb.ToString("F1") + " GB is available on this machine.\r\nWindows will start paging to disk and the run will become extremely slow, and once the pagefile is exhausted too, the model will crash with OutOfMemoryException.\r\nDo NOT start this run here: use a smaller DEM, fewer soil layers, segment the landscape into parts, or run on a machine with more RAM.", "Memory critical", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (estimate_gb > 0.75 * avail_gb)
                {
                    MessageBox.Show("Warning: this DEM (" + nr + " x " + nc + " cells, " + layers + " soil layers) needs roughly " + estimate_gb.ToString("F1") + " GB of RAM for the model arrays, but only about " + avail_gb.ToString("F1") + " GB is available.\r\nExpect heavy swapping and a major slowdown.\r\nConsider a smaller DEM, fewer soil layers, or segmenting the landscape into parts.", "Memory warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // decide once whether per-cell blocks will run in parallel, and tell the user
            cell_layer_count = (long)nr * nc * layers;
            if (cell_layer_count >= PARALLEL_MIN_CELL_LAYERS) { parallel_cellwise = true; }
            else { parallel_cellwise = false; }
            // cap the degree of parallelism at (available processors - 2), so the UI and OS stay responsive
            int avail_cores = Environment.ProcessorCount;
            try
            {
                long mask = System.Diagnostics.Process.GetCurrentProcess().ProcessorAffinity.ToInt64();
                int n = 0;
                while (mask != 0) { n += (int)(mask & 1); mask >>= 1; }
                if (n > 0) { avail_cores = n; }
            }
            catch (Exception ex) { Debug.WriteLine("could not determine processor affinity: " + ex.Message); }
            max_dop = Math.Max(1, avail_cores - 2);
            Debug.WriteLine("execution plan: parallel cell-wise blocks " + (parallel_cellwise ? "ON" : "OFF") + ", cell-layers=" + cell_layer_count + " (threshold " + PARALLEL_MIN_CELL_LAYERS + "), cores=" + Environment.ProcessorCount + ", max_dop=" + max_dop);
            // non-blocking: show the box on a background thread so the model can already start while it is up
            Task.Run(() => MessageBox.Show("Execution plan:\r\nParallel execution of cell-wise blocks: " + (parallel_cellwise ? "ENABLED" : "disabled (DEM too small to pay off") + "\r\nDEM: " + nr + " x " + nc + " cells x " + layers + " layers = " + cell_layer_count + " cell-layers (threshold " + PARALLEL_MIN_CELL_LAYERS + ")\r\nCores available: " + Environment.ProcessorCount + ", using at most " + max_dop + " threads", "Execution plan", MessageBoxButtons.OK, MessageBoxIcon.Information));
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        // Math.Pow, but uses plain multiplications when the exponent is a small whole number
        // (much faster; for those exponents the result equals repeated multiplication).
        // Falls back to Math.Pow for any other exponent (e.g. 1.75), so it is safe for any user input.
        static double PowFast(double x, double exponent)
        {
            if (exponent == Math.Floor(exponent) && exponent >= 1 && exponent <= 8)
            {
                switch ((int)exponent)
                {
                    case 1: return x;
                    case 2: return x * x;
                    case 3: return x * x * x;
                    case 4: return x * x * x * x;
                    case 5: { double x2 = x * x; return x2 * x2 * x; }
                    case 6: { double x2 = x * x; return x2 * x2 * x2; }
                    case 7: { double x2 = x * x; double x3 = x2 * x; return x3 * x2 * x2; }
                    case 8: { double x2 = x * x; return x2 * x2 * x2 * x2; }
                }
            }
            return Math.Pow(x, exponent);
        }

        // Safe UI-input parsing: on failure, flag input_data_error, log, and warn instead of crashing
        // with an unhandled FormatException.
        double ui_double(string text, string name)
        {
            double v;
            if (double.TryParse(text, System.Globalization.NumberStyles.Float | System.Globalization.NumberStyles.AllowThousands, System.Globalization.CultureInfo.CurrentCulture, out v)) { return v; }
            input_data_error = true;
            Debug.WriteLine("invalid numeric input for " + name + ": '" + text + "'");
            MessageBox.Show("Value '" + text + "' for " + name + " is not a valid number");
            return 0.0;
        }
        int ui_int(string text, string name)
        {
            int v;
            if (int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.CurrentCulture, out v)) { return v; }
            input_data_error = true;
            Debug.WriteLine("invalid integer input for " + name + ": '" + text + "'");
            MessageBox.Show("Value '" + text + "' for " + name + " is not a valid integer");
            return 0;
        }

        // Runs a per-cell body over the whole grid. Uses Parallel.For when the grid is big enough
        // for the parallelism to pay off (parallel_cellwise is set at startup from the DEM size);
        // otherwise runs sequentially. Bodies must only write per-cell state (no shared scratch fields).
        void run_cellwise(Action<int, int> body)
        {
            if (parallel_cellwise)
            {
                ParallelOptions opt = new ParallelOptions();
                if (max_dop > 0) { opt.MaxDegreeOfParallelism = max_dop; }
                Parallel.For(0, nr, opt, r =>
                {
                    for (int c = 0; c < nc; c++) { body(r, c); }
                });
            }
            else
            {
                for (int r = 0; r < nr; r++)
                {
                    for (int c = 0; c < nc; c++) { body(r, c); }
                }
            }
        }

        // Per-process benchmarking. Calls are compiled out in Release builds ([Conditional("DEBUG")]),
        // so bench_start/bench_end/bench_dump cost nothing there. Times accumulate over ALL timesteps.
        Stopwatch bench_sw = new Stopwatch();
        System.Collections.Generic.Dictionary<string, double> bench_ms = new System.Collections.Generic.Dictionary<string, double>();

        // System.Random is NOT thread-safe; all rand.* calls that can happen inside parallel
        // (run_cellwise / wavefront) code must go through this lock to keep the single seed intact.
        static readonly object rand_lock = new object();
        static int rand_next(int minInclusive, int maxExclusive) { lock (rand_lock) { return rand.Next(minInclusive, maxExclusive); } }

        [Conditional("DEBUG")]
        void bench_start() { bench_sw.Restart(); }

        [Conditional("DEBUG")]
        void bench_end(string label)
        {
            bench_sw.Stop();
            double v;
            bench_ms.TryGetValue(label, out v);
            bench_ms[label] = v + bench_sw.Elapsed.TotalMilliseconds;
        }

        [Conditional("DEBUG")]
        void bench_dump(string workdir)
        {
            try
            {
                var items = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, double>>(bench_ms);
                items.Sort((a, b) => b.Value.CompareTo(a.Value));
                double total = 0;
                foreach (var kv in items) { total += kv.Value; }
                var lines = new System.Collections.Generic.List<string>();
                lines.Add("process,total_ms,share");
                foreach (var kv in items)
                {
                    lines.Add(kv.Key + "," + kv.Value.ToString("F1") + "," + (total > 0 ? (100.0 * kv.Value / total).ToString("F1") + "%" : "0%"));
                }
                lines.Add("TOTAL," + total.ToString("F1") + ",100%");
                System.IO.File.WriteAllLines(workdir + "\\process_times_ms.log", lines);
                Debug.WriteLine("process timing dump written to " + workdir + "\\process_times_ms.log (total " + total.ToString("F0") + " ms)");
            }
            catch (Exception ex) { Debug.WriteLine("bench_dump failed: " + ex.Message); }
        }

        bool search_nodataneighbour(int row, int col)
        {
            bool ndn = false;
            for (i = (-1); i <= 1; i++)
            {
                for (j = (-1); j <= 1; j++)
                {
                    if ((((row + i) < 0) | ((row + i) >= nr)) | (((col + j) < 0) | ((col + j) >= nc)))
                    {
                        ndn = true;
                    }
                }
            }
            return (ndn);
        }

        private void find_negative_texture()
        {
            for (int rr = 0; rr < nr; rr++)
            {
                for (int cc = 0; cc < nc; cc++)
                {
                    for (int ll = 0; ll < max_soil_layers; ll++)
                    {
                        for (int tt = 0; tt < 5; tt++)
                        {
                            if (texture_kg[rr, cc, ll, tt] < 0)
                            {
                                Debug.WriteLine("err_nt1");
                            }
                        }
                    }
                }
            }
        }
    }
}
