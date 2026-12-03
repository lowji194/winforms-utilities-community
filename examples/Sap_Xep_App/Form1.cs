using System.Runtime.InteropServices;

namespace Sap_Xep_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Danh sách các chuỗi cần tìm kiếm
            List<string> searchStrings = new List<string>() { "Google", "YouTube", "Facebook" };
            List<IntPtr> windows = new List<IntPtr>();

            int windowWidth = Screen.PrimaryScreen.Bounds.Width / 3;
            int windowHeight = Screen.PrimaryScreen.Bounds.Height / 2;
            // Lặp qua từng cửa sổ và kiểm tra xem tiêu đề của chúng có chứa chuỗi tìm kiếm không
            EnumWindows(delegate (IntPtr hWnd, IntPtr lParam)
            {
                foreach (string searchText in searchStrings)
                {
                    if (WindowTitleContainsText(hWnd, searchText))
                    {
                        windows.Add(hWnd);
                        break; // Đã tìm thấy cửa sổ phù hợp, điều này có nghĩa là không cần kiểm tra các chuỗi tìm kiếm khác cho cửa sổ này
                    }
                }
                return true;
            }, IntPtr.Zero);
            int cout = 0;
            foreach (var win in windows)
            {
                int coldindex = cout % 3;
                int windowsleft = coldindex * windowWidth;
                int rowindex = cout / 3;
                int windowstop = windowHeight * rowindex;

                ShowWindow(win, SW_RESTORE);

                RECT rect;
                GetClientRect(win, out rect);

                SetWindowPos(win, IntPtr.Zero, windowsleft, windowstop, windowWidth, windowHeight, SWP_SHOWWINDOW);
                cout++;
            }
        }


        static bool WindowTitleContainsText(IntPtr hWnd, string text)
        {
            const int nChars = 256;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(nChars);
            if (GetWindowText(hWnd, sb, nChars) > 0)
            {
                string windowTitle = sb.ToString().ToLower(); // Chuyển đổi tiêu đề cửa sổ thành chữ thường
                string searchTextLower = text.ToLower(); // Chuyển đổi chuỗi tìm kiếm thành chữ thường
                if (windowTitle.Contains(searchTextLower))
                    return true;
            }
            return false;
        }

        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        const uint SWP_SHOWWINDOW = 0x0040;
        const int SW_RESTORE = 9;
    }
}
