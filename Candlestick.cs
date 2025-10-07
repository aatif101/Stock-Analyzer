using System; // This imports the namespace which contains the core functionality.
using System.Globalization; // This imports the namespace which contains the CultureInfo class. This class is used to format the date.

namespace Project3 //This is the namespace for our overall project
{
    /// <summary>
    /// This represents a single candlestick in a stock chart. This contains the date, open, high, low, close, and volume of the stock.
    /// </summary>
    public class Candlestick
    {
       

        public DateTime Date { get; set; } // This represents the date of the trading for a particular candlestick.
        public decimal Open { get; set; } // This represents the opening price of the stock for a candlestick.
        public decimal High { get; set; } // This represents the highest price of the stock for a candlestick.
        public decimal Low { get; set; } // This represents the lowest price of the stock for a candlestick.
        public decimal Close { get; set; } // This represents the closing price of the stock for a candlestick.
        public ulong Volume { get; set; } // This represents the total number of shares traded for a candlestick. Also called volume.

        /// <summary>
        /// This is the constructor for the Candlestick class. It takes a string as input and parses it to create a new Candlestick object.
        /// </summary>
        /// <param name="data">A string containing comma-separated values in the format: date,open,high,low,close,volume</param>
        public Candlestick(string data)
        {
            char[] separators = new[] { ',', '"' }; // This is an array of characters which are used as separators in the data string. We will use this to seperate the entries in the stock data file.
            var values = data.Split(separators, StringSplitOptions.RemoveEmptyEntries); // This splits the data string into an array of strings using the separators. The StringSplitOptions.RemoveEmptyEntries removes any empty entries from the array.
            if (values.Length != 6) // This verifys that the string contains only 6 values which are date, open, high, low, close and volume.
            {
                throw new ArgumentException("Invalid data format. Expected 5 values separated by commas."); // This throws an exception if the data string does not contain 6 values. This lets us know that something is wrong with the data.
            }
            Date = DateTime.ParseExact(values[0], "yyyy-MM-dd", CultureInfo.InvariantCulture); // This converts the first value in the array to a DateTime object. The format of the date is "yyyy-MM-dd". This is the format of the date in the stock data file.
            Open = decimal.Parse(values[1]); // This converts the second value in the array to a decimal. This is the opening price of the stock.
            High = decimal.Parse(values[2]); // This converts the third value in the array to a decimal. This is the highest price of the stock.
            Low = decimal.Parse(values[3]); // This converts the fourth value in the array to a decimal. This is the lowest price of the stock.
            Close = decimal.Parse(values[4]); // This converts the fifth value in the array to a decimal. This is the closing price of the stock.
            Volume = ulong.Parse(values[5]); // This converts the sixth value in the array to an unsigned long. This is the volume of the stock.
        }
        /// <summary>
        /// This is the constructor for the Candlestick class. It takes individual values as input and creates a new Candlestick object.
        /// </summary>
        /// <param name="date">the trading date of the stock</param>
        /// <param name="open">the opening price of the stock on the particular date</param>
        /// <param name="high">the highest price of the stock on a particular date</param>
        /// <param name="low">the lowest price of the stock on a particular date</param>
        /// <param name="close">the closing price of the stock on a particular date</param>
        /// <param name="volume">the totla volume of the stock traded on that particular date.</param>
        public Candlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume) // This is the constructor for the Candlestick class.
        {
            Date = date; // This assigns the date to the Date property of the Candlestick object.
            Open = open; // This assigns the open price to the Open property of the Candlestick object.
            High = high; // This assigns the high price to the High property of the Candlestick object.
            Low = low; // This assigns the low price to the Low property of the Candlestick object.
            Close = close; // This assigns the close price to the Close property of the Candlestick object.
            Volume = volume; // This assigns the volume to the Volume property of the Candlestick object.
        }
    }
}