
using System.Linq;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode2026;

public class BatteryBankJolter
{
    public static IEnumerable<long> ParseLinePart1(string line)
    {
        foreach (var c in line)
        {
            yield return (long)(c - '0');
        }
    }

    public record BatteryBank
    {
        public static BatteryBank FromJoltReadings(string readings)
        {
            return new BatteryBank
            {
                JoltReadings = [.. BatteryBankJolter.ParseLinePart1(readings)],
            };
        }

        public required List<long> JoltReadings { get; init; }

        public int HighestPowerOutputPart1
        {
            get
            {
                var max = JoltReadings.Max();
                var firstIndexOfMax = JoltReadings.IndexOf(max);
                var nextBestDigit = max;
                var nextIndexOfMax = -1;
                bool reverse = false;
                while (nextIndexOfMax < 0 && nextBestDigit > 0)
                {
                    //get ye ol next bestdigit
                    nextIndexOfMax = JoltReadings.IndexOf(nextBestDigit--, firstIndexOfMax + 1);
                }


                // we didn't find it after so we need the one before
                if (nextIndexOfMax < 0)
                {
                    reverse = true;
                    nextBestDigit = max;
                    while (nextIndexOfMax < 0 && nextBestDigit > 0 || nextIndexOfMax >= firstIndexOfMax)
                    {
                        //get ye ol next bestdigit
                        nextIndexOfMax = JoltReadings.IndexOf(nextBestDigit--);
                    }
                }

                var retval = int.Parse(!reverse
                    ? $"{JoltReadings[firstIndexOfMax]}{JoltReadings[nextIndexOfMax]}"
                    : $"{JoltReadings[nextIndexOfMax]}{JoltReadings[firstIndexOfMax]}");
                return retval;
            }
        }

        public long HighestPowerOutput(int numDigitsRemaining)
        {
            var startIndex = 0;
            var power = 0L;

            // because we have to wrap off the butt, we gotta keep looping wildly
            while (true)
            {
                // end condition is that we have no more ditigs to grab OR we've fallen off the butt
                if (numDigitsRemaining <= 0 || startIndex >= JoltReadings.Count)
                {
                    return power;
                }

                var maxValue = 0L;
                var maxIndx = -1;
                // first max-est value but don't use the digits that we cannot possibly use based off number of digits we need
                // e.g. if we need 2 digits, you can't use the last digit for the first digit
                for (var i = startIndex; i <= JoltReadings.Count - numDigitsRemaining; i++)
                {
                    if (JoltReadings[i] > maxValue)
                    {
                        maxValue = JoltReadings[i];
                        maxIndx = i;
                    }
                }

                power = 10L * power + maxValue;
                startIndex = maxIndx + 1;
                numDigitsRemaining -= 1;
            }
        }
    }
}
