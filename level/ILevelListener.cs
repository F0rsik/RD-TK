using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.level
{
    public interface ILevelListener
    {
        void TileChanged(int x, int y, int z);
        void LightColumnChanged(int x, int z, int y1, int y2);
        void AllChanged();
    }
}
