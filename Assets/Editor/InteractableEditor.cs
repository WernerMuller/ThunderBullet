using UnityEditor;

[CustomEditor(typeof(Interactible), true)]
public class InteractableEditor : Editor
{

    public override void OnInspectorGUI()
    {
        Interactible interactible = (Interactible)target;
        if (target.GetType() == typeof(EventOnlyInteractable))
        {
            interactible.promptMessage = EditorGUILayout.TextField("prompt message", interactible.promptMessage);
            EditorGUILayout.HelpBox("EventOnlyInteractiable can only use unityEvents", MessageType.Info);
            if(interactible.GetComponent<InteractionEvent>() == null)
            {
                interactible.useEvents = true;
                interactible.gameObject.AddComponent<InteractionEvent>();
            }
        }
        else
        {
            base.OnInspectorGUI();
            if (interactible.useEvents)
            {
                //If we are using events, add the component
                if (interactible.GetComponent<InteractionEvent>() == null)
                {
                    interactible.gameObject.AddComponent<InteractionEvent>();
                }
            }
            else
            {
                //we are not using the events, remove the component
                if (interactible.GetComponent<InteractionEvent>() != null)
                {
                    DestroyImmediate(interactible.GetComponent<InteractionEvent>());
                }
            }
        }


       
    }
}
