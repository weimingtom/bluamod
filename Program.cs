/*
 * Created by SharpDevelop.
 * User: admin
 * Date: 2026/1/26
 * Time: 0:18
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using bLua;

namespace blua
{
	class Program
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("Hello World!");
			
			// TODO: Implement Functionality Here
			
			if (true)
			{
				test0();
			}
			else
			{
				new Test1();
			}
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		
		private static void test0() {
			//bLuaInstance instance = new bLuaInstance(); //it will call StartTicking(), not good
			/*
			bLuaInstance instance = new bLuaInstance(new bLuaSettings()
            {
                features = bLuaSettings.SANDBOX_ALL_EXPERIMENTAL,
                tickBehavior = bLuaSettings.TickBehavior.Manual, // We tick the instance on Update
                coroutineBehaviour = bLuaSettings.CoroutineBehaviour.ResumeOnTick // We resume all coroutines on Tick
            });
			 */
			bLuaInstance instance = new bLuaInstance(new bLuaSettings()
            {
                tickBehavior = bLuaSettings.TickBehavior.Manual, // We tick the instance on Update
            });
			instance.OnPrint += (args =>
            {
                string print = "";
                
                foreach (bLuaValue arg in args)
                {
                    print += arg.ToString();
                }
                
                //Debug.Log(print);
                Console.WriteLine(print);
            });
			 
			
			instance.DoString("print('Hello world2!')");
			instance.Dispose();
		}
	}
}