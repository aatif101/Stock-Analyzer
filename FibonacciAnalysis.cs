using System;
using System.Collections.Generic;
using System.Linq;

namespace Project3
{
    public class FibonacciAnalysis
    {
        // Fibonacci retracement levels
        private readonly decimal[] fibLevels = { 0.0m, 0.236m, 0.382m, 0.5m, 0.618m, 0.786m, 1.0m };

        public PeakValleyDetector.Point StartPoint { get; set; }
        public PeakValleyDetector.Point EndPoint { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal StartValue { get; set; }
        public decimal EndValue { get; set; }
        public bool IsUpWave { get; set; }

        // Array of Fibonacci values (price levels)
        public decimal[] FibonacciValues { get; private set; }

        // Array of lists to store confirmations at each Fibonacci level
        public List<Candlestick>[] Confirmations { get; private set; }

        public FibonacciAnalysis()
        {
            FibonacciValues = new decimal[fibLevels.Length];
            Confirmations = new List<Candlestick>[fibLevels.Length];

            for (int i = 0; i < Confirmations.Length; i++)
            {
                Confirmations[i] = new List<Candlestick>();
            }
        }

        public FibonacciAnalysis(PeakValleyDetector.Point start, PeakValleyDetector.Point end) : this()
        {
            StartPoint = start;
            EndPoint = end;
            StartDate = start.Candlestick.Date;
            EndDate = end.Candlestick.Date;

            if (start.Type == PeakValleyDetector.PointType.Valley)
            {
                StartValue = start.Candlestick.Low;
                EndValue = end.Candlestick.High;
                IsUpWave = true;
            }
            else
            {
                StartValue = start.Candlestick.High;
                EndValue = end.Candlestick.Low;
                IsUpWave = false;
            }
        }

        public void CalculateFibonacciValues()
        {
            decimal range = EndValue - StartValue;

            for (int i = 0; i < fibLevels.Length; i++)
            {
                FibonacciValues[i] = StartValue + (range * fibLevels[i]);
            }

            // If it's a down wave, reverse the order
            if (!IsUpWave)
            {
                Array.Reverse(FibonacciValues);
            }
        }

        public void DetectConfirmations(List<Candlestick> candlesticks, decimal tolerance = 0.0001m)
        {
            // Clear previous confirmations
            for (int i = 0; i < Confirmations.Length; i++)
            {
                Confirmations[i].Clear();
            }

            // Find candlesticks ONLY within the date range
            var relevantCandlesticks = candlesticks
                .Where(c => c.Date >= StartDate && c.Date <= EndDate)
                .ToList();

            // Use the passed tolerance parameter
            foreach (var candle in relevantCandlesticks)
            {
                for (int i = 0; i < FibonacciValues.Length; i++)
                {
                    decimal fibValue = FibonacciValues[i];
                    // Check if any OHLC value is within tolerance of the Fibonacci level
                    if (IsWithinTolerance(candle.Open, fibValue, tolerance) ||
                        IsWithinTolerance(candle.High, fibValue, tolerance) ||
                        IsWithinTolerance(candle.Low, fibValue, tolerance) ||
                        IsWithinTolerance(candle.Close, fibValue, tolerance))
                    {
                        Confirmations[i].Add(candle);
                    }
                }
            }
        }

        // Helper method to check if a price is within tolerance of a target value
        private bool IsWithinTolerance(decimal price, decimal target, decimal tolerance)
        {
            // Calculate the relative difference
            decimal relativeDistance = Math.Abs(price - target) / target;
            return relativeDistance <= tolerance;
        }

        public int GetTotalConfirmationCount()
        {
            int count = 0;
            for (int i = 0; i < Confirmations.Length; i++)
            {
                count += Confirmations[i].Count;
            }
            return count;
        }
    }
}