using System;
using System.Collections.Generic;
using System.Linq;

namespace Tools.Desktop.Services
{
    public class UuidGeneratorService
    {
        /// <summary>
        /// Generates a single UUID
        /// </summary>
        /// <returns>A new UUID string</returns>
        public string GenerateSingleUuid()
        {
            return Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Generates multiple UUIDs
        /// </summary>
        /// <param name="count">Number of UUIDs to generate (max 1000)</param>
        /// <returns>List of UUID strings</returns>
        public List<string> GenerateMultipleUuids(int count)
        {
            if (count <= 0)
                return new List<string>();

            if (count > 1000)
                count = 1000;

            return Enumerable.Range(0, count)
                           .Select(_ => Guid.NewGuid().ToString())
                           .ToList();
        }

        /// <summary>
        /// Generates multiple UUIDs with different format options
        /// </summary>
        /// <param name="count">Number of UUIDs to generate</param>
        /// <param name="format">UUID format (N, D, B, P)</param>
        /// <returns>List of formatted UUID strings</returns>
        public List<string> GenerateMultipleUuids(int count, string format)
        {
            if (count <= 0)
                return new List<string>();

            if (count > 1000)
                count = 1000;

            return Enumerable.Range(0, count)
                           .Select(_ => Guid.NewGuid().ToString(format))
                           .ToList();
        }

        /// <summary>
        /// Gets available UUID format options
        /// </summary>
        /// <returns>Dictionary of format codes and descriptions</returns>
        public Dictionary<string, string> GetFormatOptions()
        {
            return new Dictionary<string, string>
            {
                { "D", "Default (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx)" },
                { "N", "No Hyphens (xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx)" },
                { "B", "Braces ({xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx})" },
                { "P", "Parentheses ((xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx))" }
            };
        }
    }
}