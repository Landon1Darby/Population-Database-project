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

        // Sorts the DataGridView alphabetically by city name (A to Z)
        // ASC = ascending order (A to Z / lowest to highest)
        private void Byname_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "City ASC";
        }
        // Sorts the DataGridView by population from lowest to highest
        // ASC = ascending order (A to Z / lowest to highest)
        private void Lowest_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "Population ASC";
        }
        // Sorts the DataGridView by population from highest to lowest
        // DESC = descending order (highest to lowest)
        private void Highest_Click(object sender, EventArgs e)
        {
            cityBindingSource.Sort = "Population DESC";
        }

        // Calculates the total population of all cities combined
        // Loops through every row in the City table, grabs each Population value,
        // and adds them all together. :N0 formats the number with commas
        private void Totalpop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double total = table.AsEnumerable().Sum(r => r.Field<double>("Population"));
            MessageBox.Show($"Total Population: {total:N0}");
        }

        // Calculates the average population across all cities
        // Loops through every row, grabs each Population value,
        // then divides the total by the number of cities (20)
        // :N0 formats the number with commas 
        private void AvgPop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double avg = table.AsEnumerable().Average(r => r.Field<double>("Population"));
            MessageBox.Show($"Average Population: {avg:N0}");
        }

        // Finds the highest population value in the City table
        // Max() compares every Population value and returns the largest one
        private void Highestpop_Click(object sender, EventArgs e)
        {
            var table = populationDBDataSet.City;
            double highest = table.AsEnumerable().Max(r => r.Field<double>("Population"));
            MessageBox.Show($"Highest Population: {highest:N0}");
        }

        // Finds the lowest population value in the City table
        // Min() compares every Population value and returns the smallest one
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
            cityBindingSource.Sort = "";                          // Remove any sorting
            cityTableAdapter.Fill(populationDBDataSet.City);      // Reload data from database
        }

        // AsEnumerable() converts the DataTable into a loopable list so LINQ can work with it.
        // r => r.Field<double>("Population") is a lambda expression where r is each row,
        // => means "do this", and Field<double>("Population") grabs the Population value as a double.


    }

}
