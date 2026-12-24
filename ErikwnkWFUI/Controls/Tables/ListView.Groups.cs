using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Native;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    // The headers of the groups. The system writes them in a fixed blue that cannot be read on a dark list, and offers no color for it:
    // they are drawn here, when the list asks how a group is to be drawn.
    public partial class ListView
    {
        // WM_NOTIFY as the parent hands it back to the control, and what it asks.
        private const int ReflectedNotify = 0x2000 + 0x004E;
        private const int CustomDraw = -12;
        private const int PrePaint = 0x00000001;
        private const int SkipDefault = 0x00000004;
        private const int ItemIsGroup = 1;

        private const int LVM_GETGROUPINFO = 0x1000 + 149;
        private const int LVM_GETGROUPSTATE = 0x1000 + 92;
        private const int LVM_GETGROUPRECT = 0x1000 + 98;
        private const int LVM_GETGROUPCOUNT = 0x1000 + 152;
        private const int LVM_GETGROUPINFOBYINDEX = 0x1000 + 153;
        private const int GroupId = 0x00000010;
        private const int GroupRectOfHeader = 1;
        private const int GroupHeaderText = 0x00000001;
        private const int GroupAlign = 0x00000008;
        private const int GroupCollapsed = 0x00000001;
        private const int GroupCollapsible = 0x00000008;
        private const int GroupTextCentered = 0x00000002;
        private const int GroupTextRight = 0x00000004;

        [StructLayout(LayoutKind.Sequential)]
        private struct GroupDrawNotice
        {
            public IntPtr Window;
            public IntPtr ControlId;
            public int Code;
            public int Stage;
            public IntPtr Dc;
            public NativeRect Area;
            public IntPtr Item;
            public int ItemState;
            public IntPtr ItemData;
            public int TextColor;
            public int TextBackColor;
            public int SubItem;
            public int ItemType;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct GroupInfo
        {
            public int Size;
            public int Mask;
            public IntPtr Header;
            public int HeaderLength;
            public IntPtr Footer;
            public int FooterLength;
            public int Id;
            public int StateMask;
            public int State;
            public int Align;
        }

        // True when the message was the drawing of a group header and it has been drawn.
        private bool TryDrawGroupHeader(ref Message m)
        {
            // (Every notice starts with two handles and its code; only that of a drawing is as long as the struct read here.)
            if (Marshal.ReadInt32(m.LParam, IntPtr.Size * 2) != CustomDraw)
                return false;

            GroupDrawNotice notice = (GroupDrawNotice)Marshal.PtrToStructure(m.LParam, typeof(GroupDrawNotice));

            if (notice.Stage != PrePaint || notice.ItemType != ItemIsGroup || HasGroupExtras())
                return false;

            int id = notice.Item.ToInt32();
            if (!TryGetGroupRect(id, GroupRectOfHeader, out Rectangle area))
                return false;

            if (area.Width <= 0 || area.Height <= 0 || notice.Dc == IntPtr.Zero)
                return false;

            string text = GetGroupHeader(id, out int align);

            using (Graphics graphics = Graphics.FromHdc(notice.Dc))
                DrawGroupHeader(graphics, area, text, align, id);

            m.Result = (IntPtr)SkipDefault;

            return true;
        }

        // With groups the rows do not stand in the order of the items, and headers lie between and below them: what is shown of
        // the list, from the top down, as the top and bottom of every header and every row.
        private List<Point> GetGroupedParts()
        {
            List<Point> parts = new List<Point>();

            if (!IsHandleCreated)
                return parts;

            int count = (int)SendMessage(Handle, LVM_GETGROUPCOUNT, IntPtr.Zero, IntPtr.Zero);
            IntPtr data = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GroupInfo)));

            try
            {
                for (int i = 0; i < count; i++)
                {
                    GroupInfo info = new GroupInfo { Size = Marshal.SizeOf(typeof(GroupInfo)), Mask = GroupId };
                    Marshal.StructureToPtr(info, data, false);
                    SendMessage(Handle, LVM_GETGROUPINFOBYINDEX, (IntPtr)i, data);
                    info = (GroupInfo)Marshal.PtrToStructure(data, typeof(GroupInfo));

                    if (TryGetGroupRect(info.Id, GroupRectOfHeader, out Rectangle header))
                        parts.Add(new Point(header.Top, header.Bottom));
                }
            }
            finally
            {
                Marshal.FreeHGlobal(data);
            }

            for (int i = 0; i < Items.Count; i++)
            {
                if (TryGetRowBounds(i, out Rectangle row))
                    parts.Add(new Point(row.Top, row.Bottom));
            }

            parts.Sort((a, b) => a.X.CompareTo(b.X));

            return parts;
        }

        private bool IsGrouped
        {
            get { return ShowGroups && Groups.Count > 0; }
        }

        private bool TryGetGroupRect(int id, int part, out Rectangle area)
        {
            NativeRect rect = new NativeRect { Top = part };
            bool found = SendMessage(Handle, LVM_GETGROUPRECT, (IntPtr)id, ref rect) != IntPtr.Zero;
            area = found ? Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom) : Rectangle.Empty;

            return found;
        }

        // Footers, subtitles, links and pictures of a group (net 5 and later) are drawn by the system only: a list that has them keeps its
        // headers, so that nothing of them is lost.
        private bool HasGroupExtras()
        {
#if NET48
            return false;
#else
            foreach (ListViewGroup group in Groups)
            {
                if (!string.IsNullOrEmpty(group.Footer) || !string.IsNullOrEmpty(group.Subtitle) || !string.IsNullOrEmpty(group.TaskLink)
                    || group.TitleImageIndex >= 0 || !string.IsNullOrEmpty(group.TitleImageKey))
                    return true;
            }

            return false;
#endif
        }

        private string GetGroupHeader(int id, out int align)
        {
            const int Length = 512;
            IntPtr buffer = Marshal.AllocHGlobal(Length * 2);
            IntPtr data = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GroupInfo)));

            try
            {
                Marshal.WriteInt16(buffer, 0);
                GroupInfo info = new GroupInfo { Size = Marshal.SizeOf(typeof(GroupInfo)), Mask = GroupHeaderText | GroupAlign, Header = buffer, HeaderLength = Length };
                Marshal.StructureToPtr(info, data, false);
                SendMessage(Handle, LVM_GETGROUPINFO, (IntPtr)id, data);
                info = (GroupInfo)Marshal.PtrToStructure(data, typeof(GroupInfo));
                align = info.Align;

                return info.Header == IntPtr.Zero ? string.Empty : Marshal.PtrToStringUni(info.Header);
            }
            finally
            {
                Marshal.FreeHGlobal(data);
                Marshal.FreeHGlobal(buffer);
            }
        }

        // The background of the list, the text in the bold header font, the line in the color of the lines, and the triangle of a group
        // that can be closed.
        private void DrawGroupHeader(Graphics graphics, Rectangle area, string text, int align, int id)
        {
            using (var background = new SolidBrush(Dimmed(BackColor)))
                graphics.FillRectangle(background, area);

            Color color = GetEffectiveColor(RowForeColor);
            int left = area.Left + Px(CellTextLeft96);
            int right = area.Right - Px(CellTextLeft96);

            int state = (int)SendMessage(Handle, LVM_GETGROUPSTATE, (IntPtr)id, (IntPtr)(GroupCollapsed | GroupCollapsible));

            if ((state & GroupCollapsible) != 0)
            {
                string triangle = (state & GroupCollapsed) != 0 ? "\u25BA" : UIStyles.Symbols.TriangleDown;
                int side = area.Height;
                TextRenderer.DrawText(graphics, triangle, Font, new Rectangle(right - side, area.Top, side, side), color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                right -= side;
            }

            TextFormatFlags place = (align & GroupTextCentered) != 0 ? TextFormatFlags.HorizontalCenter
                : (align & GroupTextRight) != 0 ? TextFormatFlags.Right
                : TextFormatFlags.Left;
            TextFormatFlags flags = place | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            Rectangle textArea = new Rectangle(left, area.Top, Math.Max(0, right - left), area.Height);

            TextRenderer.DrawText(graphics, text, HeaderFont, textArea, color, flags);

            // The line beside the text, where the text leaves room for it.
            int width = TextRenderer.MeasureText(graphics, text, HeaderFont, textArea.Size, flags).Width;

            if (place == TextFormatFlags.Left && left + width + Px(CellTextLeft96) < right)
            {
                using (var line = new Pen(Dimmed(BorderColor)))
                    graphics.DrawLine(line, left + width + Px(CellTextLeft96), area.Top + area.Height / 2, right, area.Top + area.Height / 2);
            }
        }
    }
}
