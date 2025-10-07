using System.Collections.Generic; // This imports the namespace containing List<T>.
using System.IO; // This imports the namespace containing StreamReader and other handling classes.


namespace Project3 //This is the namespace for our overall project
{
    /// <summary>
    /// This class reads stock data from a file and returns a list of Candlestick objects.
    /// </summary>
    public class StockReader
    {
        /// <summary>
        /// This method reads stock data from a file and converts each row into a candlestick object.
        /// </summary>
        /// <param name="filePath"> This string contains the complete path to the stock data file which is needed to be processed.</param>
        /// <returns>This returns a list which will contain all the rows of the stock data file as candlestick objects.</returns>
        public List<Candlestick> ReadCandlestickFromFile(string filePath)
        {
            var candlesticks = new List<Candlestick>(); // This is a new empty list to store the candlestick objects.

            using (var reader = new StreamReader(filePath)) // This opens the file at the given. StreamReader is used to read the file. The using function ensures that the file is closed after the operation is done.
            {
                string line = reader.ReadLine(); // This reads the first line of the file. This file contains the column names so this is not required by us.
                while ((line = reader.ReadLine()) != null) // This while loop reads the file line by line until the end of the file.
                {
                    var candlestick = new Candlestick(line); // This creates a new candlestick object from the line read from the file.
                    candlesticks.Add(candlestick); // This adds the newly created candlestick object to the list.
                }
            }
                return candlesticks; // This returns the list of candlestick objects.
        }

    }
}