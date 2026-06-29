using UnityEngine;

[System.Serializable]
public class BenefitData
{
    public string text;         // "Vacaciones pagadas"
    public bool isLaw;          // true = ley, false = extra
    [TextArea] public string explanation; // micro-info para enseñar al acertar/errar
}
