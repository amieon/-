using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;


namespace 自动打字器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // 在类内部添加以下定义
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern short VkKeyScan(char ch);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx, dy, mouseData;
            public uint dwFlags, time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL, wParamH;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_UNICODE = 0x0004;
        private void button1_Click(object sender, EventArgs e)
        {
            string text = richTextBox1.Text;

            Thread.Sleep(3000);   // 3秒内切换到目标窗口

            foreach (char c in text)
            {
                if (c == '\n')     // 遇到换行符
                {
                    SendEnter();   // 发送 Enter 键
                }
                else if (c == '\r')
                {
                    // 忽略回车符（Windows 下换行为 \r\n，\n 已经处理，\r 跳过即可）
                    continue;
                }
                else
                {
                    SendUnicodeChar(c);
                }

                Thread.Sleep(30);  // 保持原有的字符间隔
            }
        }
        private void SendEnter()
        {
            INPUT[] inputs = new INPUT[2];

            // 按下 Enter
            inputs[0] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0x0D,          // VK_RETURN 的虚拟键码
                        wScan = 0,
                        dwFlags = 0,          // 按下
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };

            // 抬起 Enter
            inputs[1] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0x0D,
                        wScan = 0,
                        dwFlags = KEYEVENTF_KEYUP,   // 抬起
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };

            SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
        private void SendUnicodeChar(char c)
        {
            // 按下
            INPUT[] inputs = new INPUT[2];

            // Key Down
            inputs[0] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0,
                        wScan = c,                          // 直接传入 Unicode 字符
                        dwFlags = KEYEVENTF_UNICODE,         // 使用 Unicode 模式
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };

            // Key Up
            inputs[1] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0,
                        wScan = c,
                        dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP,  // 抬起
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };

            SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
