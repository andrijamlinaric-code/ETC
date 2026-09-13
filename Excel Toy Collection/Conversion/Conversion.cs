using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Excel_Toy_Collection.Conversion
{
    public partial class Conversion : Form
    {
        public List<Units> DefaultUnits = new List<Units>
        {
            new Units("s",1,1,0,0,0,0,0,0,"second"),
            new Units("m",1,0,1,0,0,0,0,0,"metre"),
            new Units("g",0.01,0,0,1,0,0,0,0,"gram"),
            new Units("A",1,0,0,0,1,0,0,0,"ampere"),
            new Units("K",1,0,0,0,0,1,0,0,"kelvin"),
            new Units("mol",1,0,0,0,0,0,1,0,"mole"),
            new Units("cd",1,0,0,0,0,0,0,1,"candela"),
            new Units("Hz",1,-1,0,0,0,0,0,0,"hertz"),
            new Units("N",1,-2,1,1,0,0,0,0,"newton"),
            new Units("Pa",1,-2,-1,1,0,0,0,0,"pascal"),
            new Units("J",1,-2,2,1,0,0,0,0,"joule"),
            new Units("W",1,-3,2,1,0,0,0,0,"watt"),
            new Units("C",1,1,0,0,1,0,0,0,"coulomb"),
            new Units("V",1,-3,2,1,-1,0,0,0,"volt"),
            new Units("Ω",1,-3,2,1,-2,0,0,0,"ohm"),
            new Units("S",1,3,-2,-1,2,0,0,0,"siemens"),
            new Units("F",1,4,-2,-1,2,0,0,0,"farad"),
            new Units("T",1,-2,0,1,-1,0,0,0,"tesla"),
            new Units("Wb",1,-2,2,1,-1,0,0,0,"weber"),
            new Units("H",1,-2,2,1,-2,0,0,0,"henry"),
            new Units("min",60,1,0,0,0,0,0,0,"minute"),
            new Units("h",3600,1,0,0,0,0,0,0,"hour"),
            new Units("d",86400,1,0,0,0,0,0,0,"day"),
            new Units("L",0.001,0,3,0,0,0,0,0,"litre"),
            new Units("t",1000,0,0,1,0,0,0,0,"tonne"),
            new Units("bar",100000,-2,-1,1,0,0,0,0,"bar"),
            new Units("eV",1.602128E-19,-2,2,1,0,0,0,0,"electronvolt"),
        };
        public Conversion()
        {
            InitializeComponent();
        }

        private void Conversion_Load(object sender, EventArgs e)
        {
            cmbPrefix1.Items.Clear();
            cmbPrefix1.Items.AddRange(Enum.GetValues(typeof(prefix)).Cast<object>().OrderBy(x => -(int)x).ToArray());
            cmbPrefix1.SelectedItem = prefix.none;
            cmbPrefix2.Items.Clear();
            cmbPrefix2.Items.AddRange(Enum.GetValues(typeof(prefix)).Cast<object>().OrderBy(x => -(int)x).ToArray());
            cmbPrefix2.SelectedItem = prefix.none;
            cmbUnit1.Items.Clear();
            cmbUnit1.Items.AddRange(DefaultUnits.ToArray());
            cmbUnit1.SelectedIndex = 0;
            cmbUnit2.Items.Clear();
            cmbUnit2.Items.AddRange(DefaultUnits.ToArray());
            cmbUnit2.SelectedIndex = 0;
            lstUnits.DataSource = DefaultUnits;
        }

        private void btnGetValue_Click(object sender, EventArgs e)
        {
            Range rng;
            try
            {
                rng = Globals.ThisAddIn.Application.InputBox("Select values", "Number", Type: 8);
            }catch(Exception ex)
            {
                MessageBox.Show("Getting the range failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double val;
            if (!(rng.Cells[1,1].Value is double))
            {
                MessageBox.Show("What you selected is not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtInputValue.Text = rng.Cells[1, 1].Value.ToString();
            txtInputAddress.Text = "=" + rng.Address[false,false];
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            double value;
            if (double.TryParse(txtInputValue.Text, out value) == false)
            {
                MessageBox.Show("Didn't enter a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Units from = ((Units)cmbUnit1.SelectedItem).ApplyPrefix((prefix)Enum.Parse(typeof(prefix), cmbPrefix1.SelectedItem.ToString()));
            //Units into = ((Units)cmbUnit2.SelectedItem).ApplyPrefix((prefix)Enum.Parse(typeof(prefix), cmbPrefix2.SelectedItem.ToString()));
            prefix prefix1 = prefix.none;
            prefix prefix2 = prefix.none;
            try
            {
                prefix1 = (prefix)Enum.Parse(typeof(prefix), cmbPrefix1.SelectedItem.ToString());
                prefix2 = (prefix)Enum.Parse(typeof(prefix), cmbPrefix2.SelectedItem.ToString());
            }
            catch(Exception ex)
            {
                MessageBox.Show("You did not set the prefix", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Units from = prefix1 * (Units)cmbUnit1.SelectedItem;
            Units into = prefix2 * (Units)cmbUnit2.SelectedItem;
            double ConvRate = Units.ConversionRate(from, into);
            txtOutputValue.Text = (ConvRate * value).ToString();
            txtOutputAddress.Text = $"={ConvRate}*{txtInputAddress.Text.Substring(1)}";
        }

        private void lstUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            Units selected = lstUnits.SelectedItem as Units;
            if (selected == null)
            {
                return;
            }
            nudTime.Value = selected.s;
            nudLength.Value = selected.m;
            nudMass.Value = selected.kg;
            nudCurrent.Value = selected.A;
            nudTemperature.Value = selected.K;
            nudAmountOfSubstance.Value = selected.mol;
            nudLuminousIntensity.Value = selected.cd;
            txtSymbol.Text = selected.symbol;
            txtCoeficient.Text = selected.coeficient.ToString();
            txtDescription.Text = selected.fullName;
        }

        private void btnAddUnit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSymbol.Text))
            {
                MessageBox.Show("Symbol is necessary", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double cof;
            if (double.TryParse(txtCoeficient.Text, out cof) == false)
            {
                MessageBox.Show("Coeficient is not a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DefaultUnits.Add(new Units(
                txtSymbol.Text,
                cof,
                nudTime.Value,
                nudLength.Value,
                nudMass.Value,
                nudCurrent.Value,
                nudTemperature.Value,
                nudAmountOfSubstance.Value,
                nudLuminousIntensity.Value,
                txtDescription.Text
                ));
            cmbUnit1.Items.Clear();
            cmbUnit1.Items.AddRange(DefaultUnits.ToArray());
            cmbUnit1.SelectedIndex = 0;
            cmbUnit2.Items.Clear();
            cmbUnit2.Items.AddRange(DefaultUnits.ToArray());
            cmbUnit2.SelectedIndex = 0;
            lstUnits.DataSource = DefaultUnits;
        }
    }
    public enum prefix
    {
        Q = 30,
        R = 27,
        Y = 24,
        Z = 21,
        E = 18,
        P = 15,
        T = 12,
        G = 9,
        M = 6,
        k = 3,
        h = 2,
        da = 1,
        none = 0,
        d = -1,
        c = -2,
        m = -3,
        μ = -6,
        n = -9,
        p = -12,
        f = -15,
        a = -18,
        z = -21,
        y = -24,
        r = -27,
        q = -30
    };
    public class Units
    {
        public string symbol;
        public string fullName;
        public double coeficient;
        public decimal s;
        public decimal m;
        public decimal kg;
        public decimal A;
        public decimal K;
        public decimal mol;
        public decimal cd;
        public Units (string sym, double c = 1, decimal _s =0, decimal _m = 0, decimal _kg = 0, decimal _A = 0, decimal _K = 0, decimal _mol = 0, decimal _cd = 0, string desc="")
        {
            symbol = sym;
            coeficient = c;
            fullName = desc;
            s = _s;
            m = _m;
            kg = _kg;
            A = _A;
            K = _K;
            mol = _mol;
            cd = _cd;
        }
        public Units(prefix p, Units u)
        {
            symbol = u.symbol;
            coeficient = u.coeficient * Math.Pow(10, (double)p);
            s = u.s;
            m = u.m;
            kg = u.kg;
            A = u.A;
            K = u.K;
            mol = u.mol;
            cd = u.cd;
        }
        public static bool Equivalent(Units a, Units b)
        {
            return (a.s == b.s) &&
                (a.m == b.m) &&
                (a.kg == b.kg) &&
                (a.A == b.A) &&
                (a.K == b.K) &&
                (a.mol == b.mol) &&
                (a.cd == b.cd);
        }

        public static double Convert(double a, Units unit1, Units unit2)
        {
            if (!Equivalent(unit1, unit2)) return double.NaN;
            return a*(unit1.coeficient/unit2.coeficient);
        }

        override public string ToString()
        {
            return symbol;
        }

        public Units ApplyPrefix(prefix p)
        {
            return new Units(symbol, coeficient * Math.Pow(10, (double)p), s, m, kg, A, K, mol, cd);
        }

        public static double ConversionRate(Units unit1, Units unit2)
        {
            if (!Equivalent(unit1, unit2)) return double.NaN;
            return (unit1.coeficient / unit2.coeficient);
        }

        public static Units operator*(prefix p, Units u)
        {
            return new Units(p, u);
        }

    }
    
}
