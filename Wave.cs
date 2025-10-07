// These are the namespaces being used in the file to allow for better organization of the code
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project3 //This is the namespace for our overall project
{
    public class Wave //This is the class for the Wave object
    {
        /// <summary>
        /// Start date of the wave
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// End date of the wave
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Starting value (high for down wave, low for up wave)
        /// </summary>
        public decimal StartValue { get; set; }

        /// <summary>
        /// Ending value (low for down wave, high for up wave)
        /// </summary>
        public decimal EndValue { get; set; }

        /// <summary>
        /// Whether this is an up wave (true) or down wave (false)
        /// </summary>
        public bool IsUpWave { get; set; }

        /// <summary>
        /// Index of the starting candlestick in the list
        /// </summary>
        public int StartIndex { get; set; }

        /// <summary>
        /// Index of the ending candlestick in the list
        /// </summary>
        public int EndIndex { get; set; }

        /// <summary>
        /// Returns a string representation of the wave (start date - end date)
        /// </summary>
        public override string ToString() //This is the ToString method for the Wave object
        {
            return $"{StartDate.ToShortDateString()} to {EndDate.ToShortDateString()}"; //This returns a string representation of the wave
        }
    }
}
