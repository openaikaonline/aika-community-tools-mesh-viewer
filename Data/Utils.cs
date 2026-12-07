using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh_Viewer.Data
{
    public class Vector2
    {
        const string FORMAT_VECTOR2 = "0.######";

        public readonly float x, y;
        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public string ToStr()
        {
            return String.Format("{0} {1}",
                this.x.ToString(FORMAT_VECTOR2),
                this.y.ToString(FORMAT_VECTOR2)).Replace(",", ".");
        }
    }

    public class Vector3
    {
        const string FORMAT_VECTOR3 = "0.######";

        public readonly float x, y, z;
        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        
        public string ToStr()
        {
            return String.Format("{0} {1} {2}", 
                this.x.ToString(FORMAT_VECTOR3),
                this.y.ToString(FORMAT_VECTOR3),
                this.z.ToString(FORMAT_VECTOR3)).Replace(",", ".");
        }
    }

    public class Quaternion
    {
        public readonly float w, x, y, z;
        public Quaternion(float w, float x, float y, float z)
        {
            this.w = w;
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

}
