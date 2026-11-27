using UnityEngine;
using UnityEngine.UI;
namespace ProteinWeb
{
    public class ProteinProduct : MonoBehaviour
    {
        public string displayName = "Protein Bar";
        public int grams = 44;
        public Transform label;
        public float labelHeight = .24f;
        public bool Counted { get; set; }
        Vector3 homePosition, homeScale;
        Quaternion homeRotation;
        Transform homeParent;
        Collider[] colliders;
        bool[] colliderStates;
        Renderer[] renderers;
        Color[] baseColors;
        Text labelText;

        public void Initialize()
        {
            homePosition=transform.position; homeRotation=transform.rotation;
            homeScale=transform.localScale; homeParent=transform.parent;
            colliders=GetComponentsInChildren<Collider>();
            colliderStates=new bool[colliders.Length];
            for(int i=0;i<colliders.Length;i++) colliderStates[i]=colliders[i].enabled;
            renderers=GetComponentsInChildren<Renderer>();
            baseColors=new Color[renderers.Length];
            for(int i=0;i<renderers.Length;i++) baseColors[i]=ReadBaseColor(renderers[i]);
            if(label) labelText=label.GetComponentInChildren<Text>(true);
        }

        static Color ReadBaseColor(Renderer r)
        {
            if(r==null) return Color.white;
            var m=r.sharedMaterial;
            if(m==null) return Color.white;
            if(m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if(m.HasProperty("_Color")) return m.GetColor("_Color");
            return Color.white;
        }

        // V3: stronger, more distinct colours so green/red are obvious at a glance.
        public void SetFitHighlight(int remaining, int target, bool counted)
        {
            if(renderers==null) return;
            Color goal;
            if(counted || remaining<=0) goal=new Color(.55f,.55f,.55f,1f);       // done
            else if(grams<=remaining) goal=new Color(.10f,.85f,.20f,1f);          // fits -> strong green
            else goal=new Color(.95f,.15f,.10f,1f);                               // over -> strong red
            for(int i=0;i<renderers.Length;i++)
            {
                var r=renderers[i];
                if(r==null) continue;
                var c=Color.Lerp(baseColors[i],goal,.82f);
                var m=r.material;
                if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor",c);
                if(m.HasProperty("_Color")) m.SetColor("_Color",c);
            }
        }

        // V3: show a short non-colour status label ("Fits goal" / "Over goal" / "Done").
        public void SetLabel(bool visible, string status)
        {
            if(!label) return;
            label.gameObject.SetActive(visible);
            if(visible && labelText) labelText.text=status;
        }

        void RestoreBaseColors()
        {
            if(renderers==null) return;
            for(int i=0;i<renderers.Length;i++)
            {
                var r=renderers[i];
                if(r==null) continue;
                var m=r.material;
                if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor",baseColors[i]);
                if(m.HasProperty("_Color")) m.SetColor("_Color",baseColors[i]);
            }
        }

        public void Hold(Transform anchor)
        {
            foreach(var c in colliders) c.enabled=false;
            transform.SetParent(anchor,true);
            transform.localPosition=Vector3.zero; transform.localRotation=Quaternion.Euler(0,180,0);
            if(label) label.gameObject.SetActive(false);
        }
        public void PutBack()
        {
            transform.SetParent(homeParent); transform.position=homePosition;
            transform.rotation=homeRotation; transform.localScale=homeScale;
            for(int i=0;i<colliders.Length;i++) colliders[i].enabled=colliderStates[i];
            RestoreBaseColors();
        }
    }
}
