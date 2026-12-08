using ModSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeerClothing
{
    internal class Settings : JsonModSettings
    {
        internal static Settings instance = new Settings();

        [Section("Deerskin Cap")]

        [Name("Warmth")]
        [Description("Warmth provided by the clothing item. Default = +1.5ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsh_Warmth = 1.5f;

        [Name("Waterproofness")]
        [Description("Waterproofness provided by the clothing item. Default = 0.3 (30%)")]
        [Slider(0.1f, 1f, 10)]
        public float dsh_Waterproofness = 0.3f;

        [Name("Windproofness")]
        [Description("Windproofness provided by the clothing item. Default = +1.5ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsh_Windproofness = 1.5f;

        [Name("Protection")]
        [Description("Protection provided by the clothing item. Default = 5%")]
        [Slider(1f, 100f, 100)]
        public float dsh_Protection = 5f;

        [Name("Sprint Reduction")]
        [Description("Sprint reduction provided by the clothing item. Default = 0%")]
        [Slider(0f, 100f, 101)]
        public float dsh_SprintReduction = 0f;

        [Section("Deerskin Coat")]

        [Name("Warmth")]
        [Description("Warmth provided by the clothing item. Default = +3ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsc_Warmth = 3f;

        [Name("Waterproofness")]
        [Description("Waterproofness provided by the clothing item. Default = 0.6 (60%)")]
        [Slider(0.1f, 1f, 10)]
        public float dsc_Waterproofness = 0.6f;

        [Name("Windproofness")]
        [Description("Windproofness provided by the clothing item. Default = +3ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsc_Windproofness = 3f;

        [Name("Protection")]
        [Description("Protection provided by the clothing item. Default = 10%")]
        [Slider(1f, 100f, 100)]
        public float dsc_Protection = 10f;

        [Name("Sprint Reduction")]
        [Description("Sprint reduction provided by the clothing item. Default = 5%")]
        [Slider(0f, 100f, 101)]
        public float dsc_SprintReduction = 5f;

        [Section("Deerskin Mittens")]

        [Name("Warmth")]
        [Description("Warmth provided by the clothing item. Default = +2ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsg_Warmth = 2f;

        [Name("Waterproofness")]
        [Description("Waterproofness provided by the clothing item. Default = 0.2 (20%)")]
        [Slider(0.1f, 1f, 10)]
        public float dsg_Waterproofness = 0.2f;

        [Name("Windproofness")]
        [Description("Windproofness provided by the clothing item. Default = +2ºC")]
        [Slider(0.5f, 6f, 12)]
        public float dsg_Windproofness = 2f;

        [Name("Protection")]
        [Description("Protection provided by the clothing item. Default = 7%")]
        [Slider(1f, 100f, 100)]
        public float dsg_Protection = 7f;

        [Name("Sprint Reduction")]
        [Description("Sprint reduction provided by the clothing item. Default = 5%")]
        [Slider(0f, 100f, 101)]
        public float dsg_SprintReduction = 5f;
    }
}
