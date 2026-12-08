using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;

namespace DeerClothing;

internal sealed class Implementations : MelonMod
{
	public override void OnInitializeMelon()
	{
            Settings.instance.AddToModSettings("Deer Clothing");
        }

	public override void OnSceneWasLoaded(int buildIndex, string sceneName)
	{
       


        }

        public override void OnUpdate()
	{

	}

    }