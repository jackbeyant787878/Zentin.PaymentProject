namespace Zentin.Payment.Common.Utils
{
    /// <summary>
    /// https://www.cnblogs.com/zhaoshujie/p/12010052.html
    /// Twitter's distributed auto-increment ID snowflake algorithm
    /// </summary>
    public class IdWorker
    {
        // Starting timestamp
        private static long START_STMP = 1480166465631L;

        // Number of bits used by each part
        private static int SEQUENCE_BIT = 12; // bits used by the sequence
        private static int MACHINE_BIT = 5;   // bits used by the machine ID
        private static int DATACENTER_BIT = 5;// bits used by the datacenter

        // Maximum value of each part
        private static long MAX_DATACENTER_NUM = -1L ^ (-1L << DATACENTER_BIT);
        private static long MAX_MACHINE_NUM = -1L ^ (-1L << MACHINE_BIT);
        private static long MAX_SEQUENCE = -1L ^ (-1L << SEQUENCE_BIT);

        // Left shift of each part
        private static int MACHINE_LEFT = SEQUENCE_BIT;
        private static int DATACENTER_LEFT = SEQUENCE_BIT + MACHINE_BIT;
        private static int TIMESTMP_LEFT = DATACENTER_LEFT + DATACENTER_BIT;

        private long datacenterId = 1;  // datacenter
        private long machineId = 1;     // machine ID
        private long sequence = 0L; // sequence
        private long lastStmp = -1L;// last timestamp

        #region Singleton: fully lazy
        private static Lazy<IdWorker> lazy = new Lazy<IdWorker>(() => new IdWorker());
        public static void Initialize(long cid, long mid)
        {
            lazy = new Lazy<IdWorker>(() => new IdWorker(cid, mid));
        }
        public static IdWorker Instance { get { return lazy.Value; } }
        private IdWorker() { }
        #endregion

        public IdWorker(long cid, long mid)
        {
            if (cid > MAX_DATACENTER_NUM || cid < 0) throw new Exception($"Datacenter ID must be within (0,{MAX_DATACENTER_NUM})");
            if (mid > MAX_MACHINE_NUM || mid < 0) throw new Exception($"Machine ID must be within (0,{MAX_MACHINE_NUM})");
            datacenterId = cid;
            machineId = mid;
        }

        /// <summary>
        /// Extract the datacenter ID from a generated ID
        /// </summary>
        /// <param name="id">the generated ID</param>
        /// <returns>the datacenter ID</returns>
        public long GetDatacenterId(long id)
        {
            return (id >> DATACENTER_LEFT) & MAX_DATACENTER_NUM;
        }

        /// <summary>
        /// Extract the machine ID from a generated ID
        /// </summary>
        /// <param name="id">the generated ID</param>
        /// <returns>the machine ID</returns>
        public long GetMachineId(long id)
        {
            return (id >> MACHINE_LEFT) & MAX_MACHINE_NUM;
        }

        /// <summary>
        /// Generate the next ID
        /// </summary>
        /// <returns></returns>
        public long NextId()
        {
            long currStmp = GetNewstmp();
            if (currStmp < lastStmp) throw new Exception("Clock moved backwards; ID generation failed!");

            if (currStmp == lastStmp)
            {
                // Within the same millisecond, increment the sequence
                sequence = (sequence + 1) & MAX_SEQUENCE;
                // The sequence for this millisecond has reached its maximum
                if (sequence == 0L) currStmp = GetNextMill();
            }
            else
            {
                // In a different millisecond, reset the sequence to 0
                sequence = 0L;
            }

            lastStmp = currStmp;

            return (currStmp - START_STMP) << TIMESTMP_LEFT       // timestamp part
                          | datacenterId << DATACENTER_LEFT       // datacenter part
                          | machineId << MACHINE_LEFT             // machine ID part
                          | sequence;                             // sequence part
        }

        private long GetNextMill()
        {
            long mill = GetNewstmp();
            while (mill <= lastStmp)
            {
                mill = GetNewstmp();
            }
            return mill;
        }

        private long GetNewstmp()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        }
    }
}
