using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuleThis
{
    class GlobalFilter
    {
        public bool mainOnly = false;
        public int minWield = 0;
        public int maxWield = 0;
        public int minWork = 1;
        public int maxWork = 10;
        public int maxTinks = 10;
        public int materialId = 0;

        public GlobalFilter() { }

        public void Reset()
        {
            mainOnly = false;
            minWield = 0;
            maxWield = 0;
            minWork = 1;
            maxWork = 10;
            maxTinks = 10;
            materialId = 0;
        }

        public void ParseMinWield(string s)
        {
            minWield = Math.Max(0, Math.Min(999, ParseSafely(s)));
        }

        public void ParseMaxWield(string s)
        {
            maxWield = Math.Max(0, Math.Min(999, ParseSafely(s)));
        }

        public void ParseMinWork(string s)
        {
            minWork = Math.Max(0, Math.Min(10, ParseSafely(s)));
        }

        public void ParseMaxWork(string s)
        {
            maxWork = Math.Max(0, Math.Min(10, ParseSafely(s)));
        }
        public void ParseMaxTinks(string s)
        {
            maxTinks = Math.Max(0, Math.Min(10, ParseSafely(s)));
        }

        private int ParseSafely(string s)
        {
            try
            {
                return int.Parse(s);
            }
            catch
            {
                return -1;
            }
        }
    }
}
