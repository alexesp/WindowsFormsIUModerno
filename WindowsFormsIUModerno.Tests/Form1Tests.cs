using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Windows.Forms;
using WindowsFormsIUModerno;

namespace WindowsFormsIUModerno.Tests
{
    [TestClass]
    public class Form1Tests
    {
        private class TestForm : Form1
        {
            public string LastMessageShown { get; private set; }

            protected override void ShowMessage(string message)
            {
                // capture message instead of showing UI
                LastMessageShown = message;
            }
        }

        [TestMethod]
        public void Button1_Click_ShowsHolaAlex()
        {
            var form = new TestForm();

            // invoke the protected method via reflection
            var mi = typeof(Form1).GetMethod("button1_Click", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.FlattenHierarchy);
            Assert.IsNotNull(mi, "button1_Click method not found");

            mi.Invoke(form, new object[] { form, EventArgs.Empty });

            Assert.AreEqual("hola alex", form.LastMessageShown);
        }
    }
}
