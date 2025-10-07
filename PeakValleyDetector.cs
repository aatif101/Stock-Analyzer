// This imports the namespaces which are required by this file.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project3 // This is the namespace for our overall project
{   /// <summary>
    /// This class is used to detect peaks and valleys in a list of candlesticks based on a specified margin.
    /// </summary>
    public class PeakValleyDetector
    {
        public enum PointType // This is an enumeration which defines the type of point as Peak or Valley.
        {
            None,
            Peak,
            Valley
        }

        public class Point // This is a class which represents a point in the list of candlesticks. It contains the index of the point, the type of the point and the candlestick at that point.
        {
            public int Index { get; set; } // This is the index of the point in the list of candlesticks.
            public PointType Type { get; set; } // This is the type of the point. It can be Peak or Valley.
            public Candlestick Candlestick { get; set; } // This is the candlestick at the point.
        }

        /// <summary>
        /// Detects peaks and valleys in a list of candlesticks based on a specified margin
        /// </summary>
        /// <param name="candlesticks">List of candlesticks to analyze</param>
        /// <param name="margin">Number of candlesticks to check on each side</param>
        /// <returns>List of points identified as peaks or valleys</returns>
        public List<Point> DetectPeaksAndValleys(List<Candlestick> candlesticks, int margin)
        {
            List<Point> points = new List<Point>(); // This is a list of points which will contain the peaks and valleys.

            // Skip if not enough data
            if (candlesticks.Count < (2 * margin + 1)) // This checks if there are enough candlesticks to detect peaks and valleys.
                return points;

            for (int i = margin; i < candlesticks.Count - margin; i++) // This loop iterates over the candlesticks to detect peaks and valleys.
            {
                bool isPeak = true; // This is a flag which is set to true if the current point is a peak.
                bool isValley = true; // This is a flag which is set to true if the current point is a valley.
                // Check if current point is a peak
                for (int j = i - margin; j <= i + margin; j++) // This loop checks if the current point is a peak.
                {
                    if (j == i) continue; // Skip the current point
                    if (candlesticks[j].High >= candlesticks[i].High) // This checks if the high of the current point is less than the high of any other point in the margin.
                    {
                        isPeak = false; // If the high of the current point is less than the high of any other point in the margin, then it is not a peak.
                        break; // Break out of the loop.
                    }
                }
                // Check if current point is a valley (independently of peak check)
                for (int j = i - margin; j <= i + margin; j++) // This loop checks if the current point is a valley.
                {
                    if (j == i) continue; // Skip the current point
                    if (candlesticks[j].Low <= candlesticks[i].Low) // This checks if the low of the current point is greater than the low of any other point in the margin.
                    {
                        isValley = false; // If the low of the current point is greater than the low of any other point in the margin, then it is not a valley.
                        break; // Break out of the loop.
                    }
                }
                if (isPeak) // If the current point is a peak, then add it to the list of points.
                {
                    points.Add(new Point
                    {
                        Index = i,
                        Type = PointType.Peak,
                        Candlestick = candlesticks[i]
                    });
                }
                if (isValley) // If the current point is a valley, then add it to the list of points.
                {
                    points.Add(new Point
                    {
                        Index = i,
                        Type = PointType.Valley,
                        Candlestick = candlesticks[i]
                    });
                }
            }
            return points; // Returns the points
        }

    }
}
