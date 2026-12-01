using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace HalconCombineCsharp.attrs
{
    internal class test
    {
      
    }

    //策略抽象
    public abstract class Strategy
    {
        public abstract void AlgorithmInterface();
    }

    public class ConteStrategyA : Strategy
    {
        public override void AlgorithmInterface()
        {
            Console.WriteLine("算法A实现");
        }
    }
    public class ConteStrategyB : Strategy
    {
        public override void AlgorithmInterface()
        {
            Console.WriteLine("算法B实现");
        }
    }

    //上下文类，只负责持有策略、执行，不负责创建
    public class Context
    {
        //保存本次的策略对象
        private readonly Strategy _strategy;
        private static readonly Dictionary<string, Strategy> _stratrgyMap = new Dictionary<string, Strategy>
        {
            ["A"] = new ConteStrategyA(),
            ["B"] = new ConteStrategyB()
        };
         
        //传入key，查表拿到对应的策略实例，赋值给_stategry
        public Context(string strategyKey)
        {
            if(!_stratrgyMap.TryGetValue(strategyKey,out _strategy))
            {
                throw new ArgumentException($"不存在该策略：{strategyKey}");
            }
        }
        
        //对外统一调用方法，把请求转发给拿到的策略对象
        public void AlgorithmInterface()
        {
            _strategy.AlgorithmInterface();
        }
    }

    public class Main
    {
        public void main()
        {
            var strategy = "A";
            var context = new Context(strategy);
            context.AlgorithmInterface();
        }
    }

}