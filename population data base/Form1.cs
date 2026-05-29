using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace population_data_base
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'populationDBDataSet.City' table. You can move, or remove it, as needed.
            this.cityTableAdapter.Fill(this.populationDBDataSet.City);

        }
        // ASC = ascending order (lowest to highest)
        
        private void Byname_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "City ASC";
        }
        // ASC = ascending order (lowest to highest)
        private void Lowest_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "Population ASC";
        }
        // DESC = descending order (highest to lowest)
        private void Highest_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "Population DESC";
        }

        private void Totalpop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            // Loops through every row in the City table, grabs each Population value,
            // and calculates the result. :N0 formats the number with commas.
            double total = table.AsEnumerable().Sum(r => r.Field<double>("Population"));
            MessageBox.Show($"Total Population: {total:N0}");
        }
        // Loops through every row and calculates the mean population.
        // Average() adds all values then divides by the number of cities (20)
        private void AvgPop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double avg = table.AsEnumerable().Average(r => r.Field<double>("Population"));
            MessageBox.Show($"Average Population: {avg:N0}");
        }

        private void Highestpop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double highest = table.AsEnumerable().Max(r => r.Field<double>("Population"));
            MessageBox.Show($"Highest Population: {highest:N0}");
        }

        private void Lowestpop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double lowest = table.AsEnumerable().Min(r => r.Field<double>("Population"));
            MessageBox.Show($"Lowest Population: {lowest:N0}");
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reset_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "";
            cityTableAdapter.Fill(populationDBDataSet.City);
        }
    }
    
}
