// These are the namespaces being used in the file to allow for better organization of the code
using System.Collections.Generic;
using System.Linq;

namespace Project3 // This is the namespace for our overall project.
{
    public class WaveDetector // This is the class for the WaveDetector object
    {
        /// <summary>
        /// Detects waves based on peaks and valleys
        /// </summary>
        /// <param name="candlesticks">List of candlesticks</param>
        /// <param name="points">List of peak and valley points</param>
        /// <returns>List of detected waves</returns>
        public List<Wave> DetectWaves(List<Candlestick> candlesticks, List<PeakValleyDetector.Point> points) // This is the method to detect waves based on peaks and valleys.
        {
            List<Wave> waves = new List<Wave>(); // This is a list of waves which will contain the detected waves.

            if (points.Count < 2) // This checks if there are enough points to detect waves.
                return waves;

            // Sort points by index
            var sortedPoints = points.OrderBy(p => p.Index).ToList(); // This sorts the points by index.

            for (int i = 0; i < sortedPoints.Count - 1; i++) // This loop iterates over the sorted points to detect waves.
            {
                PeakValleyDetector.Point currentPoint = sortedPoints[i]; // This gets the current point.
                PeakValleyDetector.Point nextPoint = sortedPoints[i + 1]; // This gets the next point.
                // Skip if both points are of the same type
                if (currentPoint.Type == nextPoint.Type) // This checks if both points are of the same type.
                    continue; // Skip if both points are of the same type.
                bool isUpWave = currentPoint.Type == PeakValleyDetector.PointType.Valley; // This checks if the current point is a valley.
                Wave wave = new Wave // This creates a new wave object.
                {
                    StartDate = currentPoint.Candlestick.Date, // This assigns the start date of the wave.
                    EndDate = nextPoint.Candlestick.Date, // This assigns the end date of the wave.
                    StartValue = isUpWave ? currentPoint.Candlestick.Low : currentPoint.Candlestick.High, // This assigns the start value of the wave.
                    EndValue = isUpWave ? nextPoint.Candlestick.High : nextPoint.Candlestick.Low, // This assigns the end value of the wave.
                    IsUpWave = isUpWave, // This assigns the type of the wave.
                    StartIndex = currentPoint.Index, // This assigns the start index of the wave.
                    EndIndex = nextPoint.Index // This assigns the end index of the wave.
                };
                waves.Add(wave); // This adds the wave to the list of waves.
            }

            return waves; // This returns the list of detected waves.
        }
    }
}
