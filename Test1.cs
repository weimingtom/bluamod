/*
 * Created by SharpDevelop.
 * User: admin
 * Date: 2026/1/28
 * Time: 14:25
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using bLua;
using bLua.NativeLua;
using System.Runtime.InteropServices;

namespace blua
{
	/// <summary>
	/// Description of Test1.
	/// </summary>
	public class Test1
	{
		string UTF8ToStr(byte[] _bytes)
        {
            return System.Text.UTF8Encoding.UTF8.GetString(_bytes);
        }
		//------------------
			
		void PushValue(IntPtr state, object xxx)
		{
		
		}
		
		void Pop(IntPtr state, int n)
		{
			LuaLibAPI.lua_settop(state, -n-1);
		}
		
		int PopValue(IntPtr state)
		{
			LuaType t = (LuaType)LuaLibAPI.lua_type(state, -1); //stack top (index=-1) is Function
			if (t == LuaType.Nil) //LUA_TNIL)
			{
				Pop(state, 1);
				return 0;
			}
			else
			{
				//before here, like lua_getglobal(L, "gf");
				
				int refid = LuaXLibAPI.luaL_ref(state, Lua.LUA_REGISTRYINDEX); //LUA_REGISTRYINDEX[refid] = L[-1]; L.pop(); return refid;
				//Pop(state, 1); //FIXME:added, FIXME: removed not need
				
				LuaType t2;
				if (true)
				{
					LuaLibAPI.lua_rawgeti(state, Lua.LUA_REGISTRYINDEX, refid);
					t2 = (LuaType)LuaLibAPI.lua_type(state, -1);				
				}
				
				return refid;
			}
		
		}
		
		string GetString(IntPtr state, int n)
		{
			StrLen strlen = new StrLen();
			IntPtr ptr = LuaLibAPI.lua_tolstring(state, n, strlen);
			byte[] bytes = new byte[strlen.len];
            Marshal.Copy(ptr, bytes, 0, (int)strlen.len);
            return UTF8ToStr(bytes);
		}
		
		void LoadString(IntPtr state, string _code, string _name, object _environment)
		{
			int result = LuaXLibAPI.luaL_loadbufferx(state, _code, (IntPtr)_code.Length, _name, null);
		    if (result != 0)
		    {
		        string error = GetString(state, -1);
		        Pop(state, 1);
		        //ErrorFromLua("" + bLuaError.error_inBuffer + "", "" + bLuaError.error_stackTracebackPrepend + "" + error + "");
		        Console.WriteLine("Error: " + error);
				return;
		    }
		
//		    if (_environment != null)
//		    {
//		        PushValue(state, _environment); // Pushes the given table
//		        lua_createtable(state, 0, 0); // Pushes an empty table
//		        lua_getglobal(state, "_G"); // Pushes _G
//		        lua_setfield(state, -2, ("__index")); // Sets the stack at index to the -1 stack index's value, and pops the value
//		        lua_setmetatable(state, -2); // Pops -1 stack index and sets it to the stack value at index
//		        lua_setupvalue(state, -2, 1); // Assigns -1 stack index to the upvalue for value in stack at index
//		    }
		}
		
		int DoString(IntPtr state, string _code, string _name)
		{
		    LoadString(state, _code, _name, null);
		    
		    int result = LuaLibAPI.lua_pcallk(state, 0, 1, 0, 0, IntPtr.Zero);
		    
		    if (result != 0)
		    {
		        string error = GetString(state, -1);
		        Pop(state, 1);
		        //ErrorFromLua("" + bLuaError.error_inBuffer + "", "" + bLuaError.error_stackTracebackPrepend + "" + error + "");
		        Console.WriteLine("Error: " + error);
				return 0;
		    }
		    
		    return PopValue(state);
		}

		int main()
		{
			Console.WriteLine("Hello World!");
			
			IntPtr L = LuaXLibAPI.luaL_newstate();
			if (L == IntPtr.Zero) return 0;
		
			LuaLibAPI.luaopen_base(L);
//			LuaLibAPI.luaopen_coroutine(L);
//			LuaLibAPI.luaopen_package(L);
//			LuaLibAPI.luaopen_string(L);
//			LuaLibAPI.luaopen_utf8(L);
//			LuaLibAPI.luaopen_table(L);
//			LuaLibAPI.luaopen_math(L);
//			LuaLibAPI.luaopen_io(L);
//			LuaLibAPI.luaopen_os(L);
//			LuaLibAPI.luaopen_debug(L);
			
			//LuaXLibAPI.luaL_openlibs(L);
		    
			//int refid = DoString(L, "print(1)", "myprint");
			//int refid = DoString(L, "return function() print(123+456) end\n\n", "myprint"); //collectgarbage()
			int refid = -1;
			LuaType luaType;
			if (false) 
			{
				//DoString(L, "print(1)", "myprint");
				//LuaLibAPI.lua_pushnumber(L, 10.0);
				DoString(L, "return 10.0", "myprint");
			}
			else
			{
				luaType = (LuaType)LuaLibAPI.lua_type(L, -1); //stack top (index=-1) is Table
				//refid = DoString(L, "print(1) \n return function() print(1) end\n", "myprint");
				refid = DoString(L, "return function() collectgarbage() end", "myprint");
				luaType = (LuaType)LuaLibAPI.lua_type(L, -1); //stack top (index=-1) is Table
				LuaLibAPI.lua_checkstack(L, 1);
				LuaLibAPI.lua_rawgeti(L, Lua.LUA_REGISTRYINDEX, refid);				
				luaType = (LuaType)LuaLibAPI.lua_type(L, -1); //stack top (index=-1) is Function
			}
			
			if (false) {
				string testcode = "print(1)";
				int resultxxx = LuaXLibAPI.luaL_loadbufferx(L, testcode, (IntPtr)testcode.Length, "testcode", null);
				luaType = (LuaType)LuaLibAPI.lua_type(L, -1); //stack top (index=-1)  is Function
			}
			
			int result = LuaLibAPI.lua_pcallk(L, 0, 1, 0, 0, IntPtr.Zero);//IntPtr.Zero);
			if (result != 0)
		    {
		        string error = GetString(L, -1);
		        Pop(L, 1);
		        //ErrorFromLua("" + bLuaError.error_inBuffer + "", "" + bLuaError.error_stackTracebackPrepend + "" + error + "");
		        Console.WriteLine("Error: " + error);
				
		        LuaLibAPI.lua_close(L);
		        return 0;
		    }
			int refid2 = PopValue(L);
		
		
			LuaLibAPI.lua_close(L);
			return 0;
		}
		
		public Test1()
		{
			Console.WriteLine("Hello World!");
			
			// TODO: Implement Functionality Here
			main();
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}
