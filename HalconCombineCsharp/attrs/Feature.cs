using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalconCombineCsharp.attrs
{
    public class Feature
    {
        [Category("特征筛选属性")]
        [Description("特征名称")]
        [TypeConverter(typeof(FeaturesConver))]
        public string FeatureName { get; set; }="area";
        [Category("特征筛选属性")]
        [Description("操作符号")]
        [TypeConverter(typeof(OperationConver))]
        public string Operation { get; set; }="and";
        [Category("特征筛选属性")]
        [Description("最小值")]            
        public double Min { get; set; }
        [Category("特征筛选属性")]
        [Description("最大值")]
        public double Max { get; set; }

        // ---------- 端口 key（默认沿用旧 key，保证旧配方兼容） ----------
        [Category("端口")]
        [Description("输入区域 key；留空默认 connections")]
        public string InputRegion { get; set; } = "connections";

        [Category("端口")]
        [Description("输出区域 key；留空默认 selectedRegions")]
        public string OutputRegion { get; set; } = "selectedRegions";

        // ---------- 第二特征（可选，留空表示单特征） ----------
        [Category("第二特征")]
        [Description("第二个特征名；留空则只用第一特征")]
        public string Feature2Name { get; set; } = "";

        [Category("第二特征")]
        public double Feature2Min { get; set; }

        [Category("第二特征")]
        public double Feature2Max { get; set; }
    
    }
    public class FeaturesConver : StringConverter
    {
        //是否设置为下拉列表框
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
        {
            return true;
        }
        //是否设置支持列表框方式操作

        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
        {
            return true;
        }

        //设置列表框需要显示的数据项
        public override StandardValuesCollection? GetStandardValues(ITypeDescriptorContext? context)
        {
            return new StandardValuesCollection(new string[] { "area", "row", "column", "row1", "column1" });
        }
    }
    public class OperationConver : StringConverter
    {
        //是否设置为下拉列表框
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
        {
            return true;
        }
        //是否设置支持列表框方式操作

        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
        {
            return true;
        }

        //设置列表框需要显示的数据项
        public override StandardValuesCollection? GetStandardValues(ITypeDescriptorContext? context)
        {
            return new StandardValuesCollection(new string[] { "and", "or"});
        }
    }
}
