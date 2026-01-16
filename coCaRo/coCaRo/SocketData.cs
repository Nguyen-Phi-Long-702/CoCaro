using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace coCaRo
{
    [Serializable]

    public class SocketData
    {
        private int command;

        public int Command { get => command; set => command = value; }

        private Point point;
        public Point Point { get => point; set => point = value; }

        private string message;
        public string Message { get => message; set => message = value; }

        public SocketData(int command, string message, Point point)
        {
            this.Command = command;
            this.Point = point;
            this.Message = message;
        }

    }

    public enum SocketCommand
    {
        SEND_POINT,
        NOTIFY,
        NEW_GAME,
        UNDO,
        TIME_OUT,
        END_GAME,
        QUIT,
        SEND_NAME
    }
}
