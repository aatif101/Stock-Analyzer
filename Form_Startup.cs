
// Purpose: This file contains the code for the startup form.
// This form is the first form that the user sees when the program is run.
// It allows the user to select a stock file to load and select a date range to display.
// When the user selects a file and clicks the "Load Stock" button, the program will create a new Form_Display instance for each selected file and display them all.
// The user can then interact with the Form_Display instances to view the stock data for the selected date range.

// These namespaces are required for the form to work
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

namespace Project3 // This is the namespace for our overall project
{
    public partial class Form_Startup : Form // This class is a form that inherits from the Form class
    {
        /// <summary>
        /// Constructor for the Form_Startup class.
        /// </summary>
        public Form_Startup() // This is the constructor for the Form_Startup class
        {
            InitializeComponent();
        }
        /// <summary>
        /// This method is called when the "Load Stock" button is clicked.
        /// </summary>
        /// <param name="sender">The source of the event, typically the button control that was clicked.</param>
        /// <param name="e">The event data associated with the button click.</param>
        private void button_LoadStock_Click(object sender, EventArgs e) // This method is called when the "Load Stock" button is clicked
        {
            // Set date range to February 2021
            dateTimePicker_StartDate.Value = new DateTime(2021, 2, 1);
            dateTimePicker_EndDate.Value = new DateTime(2021, 2, 28);

            // Get the path to the stock data folder
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string stockDataPath = Path.Combine(baseDirectory, @"..\..\..\", "Project_3", "Stock Data");
            stockDataPath = Path.GetFullPath(stockDataPath);

            // Preconfigure the dialog to point to ABBV-Day.csv
            openFileDialog_LoadStock.InitialDirectory = stockDataPath;
            openFileDialog_LoadStock.FileName = "ABBV-Day.csv";

            // Show dialog - already configured to select ABBV-Day.csv
            openFileDialog_LoadStock.ShowDialog();
        }
        /// <summary>
        /// Called when the "Load Stock" file dialog is closed and the user has selected file(s).
        /// This method sets the form's title based on the first selected file and creates a new display form
        /// for each selected file, loading the stock data within the specified date range.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openFileDialog_LoadStock_FileOk(object sender, CancelEventArgs e) 
        {
            Text = openFileDialog_LoadStock.FileNames[0]; // Set the form's title to the name of the selected file

            // Get the selected dates from the startup form
            DateTime startDate = dateTimePicker_StartDate.Value; 
            DateTime endDate = dateTimePicker_EndDate.Value;

            // Keep track of all created forms
            List<Form_Display> displayForms = new List<Form_Display>();

            // Create Form_Display instances for each selected file
            foreach (string file in openFileDialog_LoadStock.FileNames)
            {
                Form_Display fd = new Form_Display(); // Create a new Form_Display instance
                fd.LoadStockFile(file, dateTimePicker_StartDate.Value, dateTimePicker_EndDate.Value); // Load the selected stock file into the Form_Display instance
                displayForms.Add(fd); // Add the Form_Display instance to the list of created forms
            }
            // Show all forms
            foreach (Form_Display form in displayForms) // Loop through each Form_Display instance
            {
                form.Show(); // Show the Form_Display instance
            }

            
        }

        private void Form_Startup_Load(object sender, EventArgs e)
        {

        }
    }
}
