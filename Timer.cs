using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211
{
    public class Timer
    {
        private const long NS_PER_SECOND = 1000000000L;
        private const long MAX_NS_PER_UPDATE = 1000000000L;
        private const int MAX_TICKS_PER_UPDATE = 100;

        private float ticksPerSecond;
        public int ticks;
        public float partialTicks;          // a
        public float timeScale = 1.0f;
        public float fps;
        public float passedTime;
        private long lastTime;

        public Timer(float ticksPerSecond)
        {
            this.ticksPerSecond = ticksPerSecond;
            this.lastTime = DateTime.Now.Ticks * 100;  // DateTime.Ticks в наносекундах
        }

        public void AdvanceTime()
        {
            long now = DateTime.Now.Ticks * 100;  // 1 tick = 100ns
            long passedNs = now - this.lastTime;
            this.lastTime = now;

            if (passedNs < 0)
                passedNs = 0;

            if (passedNs > MAX_NS_PER_UPDATE)
                passedNs = MAX_NS_PER_UPDATE;

            this.fps = NS_PER_SECOND / passedNs;
            this.passedTime += (passedNs * this.timeScale * this.ticksPerSecond) / 1.0E9f;
            this.ticks = (int)this.passedTime;

            if (this.ticks > MAX_TICKS_PER_UPDATE)
                this.ticks = MAX_TICKS_PER_UPDATE;

            this.passedTime -= this.ticks;
            this.partialTicks = this.passedTime;
        }
    }
}
