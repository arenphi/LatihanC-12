using System;
using System.Windows.Forms;

namespace SistemAkademikMini.Utils
{
    public class IdleActivityFilter : IMessageFilter
    {
        public event EventHandler UserActivityDetected;

        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEMOVE ||
                m.Msg == WM_LBUTTONDOWN ||
                m.Msg == WM_RBUTTONDOWN ||
                m.Msg == WM_MBUTTONDOWN ||
                m.Msg == WM_MOUSEWHEEL ||
                m.Msg == WM_KEYDOWN ||
                m.Msg == WM_SYSKEYDOWN)
            {
                UserActivityDetected?.Invoke(this, EventArgs.Empty);
            }
            return false;
        }
    }
}
