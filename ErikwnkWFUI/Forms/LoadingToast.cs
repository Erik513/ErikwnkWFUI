using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Forms
{
    /// <summary>
    /// A toast with a turning ring that says that something is being loaded, made by <c>UIStyles.Toasts.ShowLoading</c>. It stays until it is
    /// closed (<see cref="Done"/>, <see cref="Failed"/>, <see cref="Close"/> or <c>using</c>); a click does not close it. It may be used from
    /// any thread. The ring turns while the thread of the window is free: it stands still while that thread itself is busy.
    /// </summary>
    public sealed class LoadingToast : IDisposable
    {
        // The loading toasts of each window; the last one that is due is the one that is seen.
        private static readonly Dictionary<Form, List<LoadingToast>> Running = new Dictionary<Form, List<LoadingToast>>();

        private readonly Form _owner;
        private readonly UIColorSet _colors;
        private readonly ToastPosition _position;
        private readonly int _size;
        private LoadingToastForm _form;
        private Timer _delay;
        private string _text;
        private string _title;
        private bool _due;
        private volatile bool _closed;

        internal LoadingToast(Form owner, string text, string title, UIColorSet colors, ToastPosition position, PopupDelay delay, int size)
        {
            _owner = owner;
            _text = text;
            _title = title;
            _colors = colors;
            _position = position;
            _size = size;

            OnOwnerThread(() => Start(delay));
        }

        /// <summary>The line (or lines) beside the ring; empty for none. Can be changed while the toast is there.</summary>
        public string Text
        {
            get { return _text ?? ""; }
            set
            {
                OnOwnerThread(() =>
                {
                    _text = value;
                    _form?.SetContent(_text, _title);
                });
            }
        }

        /// <summary>A title above the text; empty for none.</summary>
        public string Title
        {
            get { return _title ?? ""; }
            set
            {
                OnOwnerThread(() =>
                {
                    _title = value;
                    _form?.SetContent(_text, _title);
                });
            }
        }

        /// <summary>Whether it has been closed.</summary>
        public bool IsClosed
        {
            get { return _closed; }
        }

        /// <summary>Whether it is on the screen now.</summary>
        public bool IsShown
        {
            get { return _form != null && !_form.IsDisposed && _form.Visible; }
        }

        /// <summary>Closes it and, with a <paramref name="message"/>, says that the work is done: a toast with a check mark in its place.</summary>
        public void Done(string message = null)
        {
            Finish(message, ToastIcon.Success);
        }

        /// <summary>Closes it and says what went wrong: a toast with the error symbol in its place.</summary>
        public void Failed(string message)
        {
            Finish(message, ToastIcon.Error);
        }

        /// <summary>Takes it away; nothing happens when it is closed already.</summary>
        public void Close()
        {
            Finish(null, ToastIcon.None);
        }

        /// <summary>The same as <see cref="Close"/>.</summary>
        public void Dispose()
        {
            Close();
        }

        private void Finish(string message, ToastIcon icon)
        {
            OnOwnerThread(() =>
            {
                if (_closed)
                    return;

                Remove();

                if (!string.IsNullOrEmpty(message) && _owner != null && !_owner.IsDisposed)
                    ToastForm.ShowToast(message, _owner, _colors, icon: icon, position: _position);
            });
        }

        // The work a toast says something about often runs on another thread: everything happens on the thread of the window.
        private void OnOwnerThread(Action action)
        {
            if (_owner == null || _owner.IsDisposed)
                return;

            if (_owner.IsHandleCreated && _owner.InvokeRequired)
                _owner.BeginInvoke(action);
            else
                action();
        }

        private void Start(PopupDelay delay)
        {
            if (_closed)
                return;

            List<LoadingToast> list;

            if (!Running.TryGetValue(_owner, out list))
            {
                list = new List<LoadingToast>();
                Running[_owner] = list;
                _owner.Activated += OnOwnerChanged;
                _owner.SizeChanged += OnOwnerChanged;
                _owner.VisibleChanged += OnOwnerChanged;
                _owner.FormClosed += OnOwnerClosed;
                _owner.Disposed += OnOwnerDisposed;
            }

            list.Add(this);

            // (Work that is over at once shows nothing.)
            if (delay == PopupDelay.Instant)
            {
                BecomeDue();

                return;
            }

            _delay = new Timer { Interval = delay.ToMilliseconds() };
            _delay.Tick += (sender, e) => BecomeDue();
            _delay.Start();
        }

        internal void BecomeDue()
        {
            _delay?.Dispose();
            _delay = null;

            if (_closed)
                return;

            _due = true;
            Refresh(_owner);
        }

        private void Remove()
        {
            _closed = true;
            _delay?.Dispose();
            _delay = null;
            _form?.Dispose();
            _form = null;

            List<LoadingToast> list;

            if (!Running.TryGetValue(_owner, out list) || !list.Remove(this))
                return;

            if (list.Count == 0)
            {
                Running.Remove(_owner);
                _owner.Activated -= OnOwnerChanged;
                _owner.SizeChanged -= OnOwnerChanged;
                _owner.VisibleChanged -= OnOwnerChanged;
                _owner.FormClosed -= OnOwnerClosed;
                _owner.Disposed -= OnOwnerDisposed;

                return;
            }

            Refresh(_owner);
        }

        // Shows the newest one that is due and hides the others of the window.
        private static void Refresh(Form owner)
        {
            List<LoadingToast> list;

            if (owner.IsDisposed || !Running.TryGetValue(owner, out list))
                return;

            LoadingToast top = list.FindLast(toast => toast._due);

            foreach (LoadingToast toast in list)
            {
                if (toast != top && toast._form != null)
                    toast._form.Hide();
            }

            top?.Show();
        }

        private void Show()
        {
            // (An owned window stays on the screen when its owner is only hidden: it goes with it here.)
            if (!_owner.Visible)
            {
                _form?.Hide();

                return;
            }

            // A window that is not in front would be pulled up by a popup it owns: it waits until it is activated.
            if (!IsShown && !PopupSupport.CanShowOver(_owner))
                return;

            if (_form == null)
            {
                _form = new LoadingToastForm(_colors, ToastForm.OwnerDpi(_owner), _size);
                _form.SetContent(_text, _title);
            }

            _form.Place(_owner, _position);
        }

        private static void OnOwnerChanged(object sender, EventArgs e)
        {
            Refresh((Form)sender);
        }

        private static void OnOwnerClosed(object sender, FormClosedEventArgs e)
        {
            RemoveAll((Form)sender);
        }

        // (A window that was disposed without having been closed, or never shown.)
        private static void OnOwnerDisposed(object sender, EventArgs e)
        {
            RemoveAll((Form)sender);
        }

        private static void RemoveAll(Form owner)
        {
            List<LoadingToast> list;

            if (!Running.TryGetValue(owner, out list))
                return;

            foreach (LoadingToast toast in list.ToArray())
                toast.Remove();
        }
    }
}
