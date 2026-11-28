using System;
using System.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// Moves between forms without leaking hidden windows.
    ///
    /// THE PROBLEM THIS FIXES
    /// ----------------------
    /// The original pattern was:
    ///
    ///     Form1 frm1 = new Form1();   // a brand NEW main menu
    ///     frm1.Show();
    ///     this.Hide();                // the old one is hidden, never closed
    ///
    /// Program.cs runs Application.Run(new Form1()), so the application only exits
    /// when THAT first Form1 closes. Hiding it and creating fresh copies meant the
    /// original stayed alive and invisible forever - the app kept running after the
    /// last visible window was shut, and every trip to the menu and back left
    /// another hidden form behind.
    ///
    /// This helper keeps the ONE real main menu and simply hides and re-shows it.
    /// The child form tells it when to come back, through the FormClosed event.
    /// </summary>
    public static class Navigator
    {
        /// <summary>
        /// Hides <paramref name="owner"/> and shows <paramref name="child"/>.
        /// When the child closes, the owner comes back automatically - so a child
        /// form's "Back" button only needs to call this.Close().
        /// </summary>
        public static void Open(Form owner, Form child)
        {
            if (child == null) return;

            if (owner != null)
            {
                child.FormClosed += delegate
                {
                    if (!owner.IsDisposed)
                    {
                        owner.Show();
                        owner.BringToFront();
                        owner.Activate();
                    }
                };

                owner.Hide();
            }

            child.Show();
        }
    }
}
