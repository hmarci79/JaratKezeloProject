using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject
{
    internal class JaratKezeloTeszt
    {
        [Test]
        public void UjJaratTeszt()
        {
            JaratKezelo jk = new JaratKezelo();
            jk.UjJarat("W123", "BUD", "LON", new DateTime(2026, 12, 10, 12, 0, 0));
            jk.Keses("W123", 15);
        }
    }
}
