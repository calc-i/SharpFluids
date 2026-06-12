// Hand-written wrapper around the SWIG-generated CoolPropPINVOKE layer.
// Not SWIG output — do NOT overwrite when regenerating the CoolProp bindings
// (see README.md in this folder).
using EngineeringUnits;
using EngineeringUnits.Units;
using Serilog;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

public class AbstractState : IDisposable
{
    private static readonly object lockObj = new();

    public HandleRef swigCPtr;
    public bool swigCMemOwn;

    internal AbstractState()
    {

    }
    internal AbstractState(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = new HandleRef(this, cPtr);
    }
    ~AbstractState()
    {
        Dispose();
    }

    // The generated PINVOKE no longer carries the hand-added
    // SWIGPendingException.ResetErrors(); discard any stale pending exception
    // the same way so the generated Set() never hits its FATAL path.
    private static void ClearPending()
    {
        if (CoolPropPINVOKE.SWIGPendingException.Pending)
            CoolPropPINVOKE.SWIGPendingException.Retrieve();
    }

    public virtual void Dispose()
    {

        lock (this)
        {
            if (swigCPtr.Handle != IntPtr.Zero)
            {
                swigCMemOwn = false;
                CoolPropPINVOKE.delete_AbstractState(swigCPtr);

                swigCPtr = new HandleRef(null, IntPtr.Zero);
            }

            GC.SuppressFinalize(this);
        }
    }

    public static AbstractState? factory(string backend, string fluid_names)
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                IntPtr cPtr = CoolPropPINVOKE.AbstractState_factory__SWIG_0(backend, fluid_names);
                AbstractState? ret = (cPtr == IntPtr.Zero) ? null : new AbstractState(cPtr, false);
                return ret;
            }
        }
    }
    public virtual void update(input_pairs input_pair, double Value1, double Value2)
    {

        //Internal look up

        lock (lockObj)
        {

            try
            {
                //CoolProp Lookup
                ClearPending();
                CoolPropPINVOKE.AbstractState_update(swigCPtr, (int)input_pair, Value1, Value2);
                if (CoolPropPINVOKE.SWIGPendingException.Pending)
                    throw CoolPropPINVOKE.SWIGPendingException.Retrieve();
            }
            catch (NullReferenceException e)
            {
                Log.Error($"SharpFluid created a null error that we are yet to figure out! {e}");
                Log.Error($"SharpFluid: What was swigCPtr: {swigCPtr}");
                throw;
            }
            catch (Exception e)
            {
                Log.Information($"SharpFluid error: {e}");
                throw;
            }
        }
    }

    //public virtual void update_with_guesses(input_pairs input_pair, double Value1, double Value2, GuessesStructure guesses)
    //{
    //    CoolPropPINVOKE.AbstractState_update_with_guesses(swigCPtr, (int)input_pair, Value1, Value2, GuessesStructure.getCPtr(guesses));
    //    if (CoolPropPINVOKE.SWIGPendingException.Pending) throw CoolPropPINVOKE.SWIGPendingException.Retrieve();
    //}

    public static double updateAir(string jarg1, string jarg2, double jarg3, string jarg4, double jarg5, string jarg6, double jarg7)
    {
        lock (lockObj)
        {

            //Internal look up
            double local = 0;

            //CoolProp Lookup
            ClearPending();
            local = CoolPropPINVOKE.HAPropsSI(jarg1, jarg2, jarg3, jarg4, jarg5, jarg6, jarg7);
            if (CoolPropPINVOKE.SWIGPendingException.Pending)
                throw CoolPropPINVOKE.SWIGPendingException.Retrieve();

            return local;
        }
    }

    public virtual string backend_name()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                var ret = CoolPropPINVOKE.AbstractState_backend_name(swigCPtr);
                ClearPending();
                return ret;
            }
        }
    }
    public virtual bool using_mass_fractions()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                var ret = CoolPropPINVOKE.AbstractState_using_mass_fractions(swigCPtr);
                ClearPending();
                return ret;
            }
        }
    }
    public void set_mass_fractions(DoubleVector mass_fractions)
    {

        lock (lockObj)
        {

            CoolPropPINVOKE.AbstractState_set_mass_fractions(swigCPtr, DoubleVector.getCPtr(mass_fractions));
            ClearPending();
            //if (CoolPropPINVOKE.SWIGPendingException.Pending) throw CoolPropPINVOKE.SWIGPendingException.Retrieve();
        }
    }
    public void set_volu_fractions(DoubleVector volu_fractions)
    {
        lock (lockObj)
        {
            CoolPropPINVOKE.AbstractState_set_volu_fractions(swigCPtr, DoubleVector.getCPtr(volu_fractions));
            ClearPending();
            //if (CoolPropPINVOKE.SWIGPendingException.Pending) throw CoolPropPINVOKE.SWIGPendingException.Retrieve();
        }
    }

    //public string GetInfo(string ParamName)
    //{

    //    lock (lockObj)
    //    {

    //        lock (lockObj)
    //        {
    //            ClearPending();
    //            return CoolPropPINVOKE.get_global_param_string(ParamName);
    //        }
    //    }
    //}

    public Temperature Tmin()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return Temperature.FromKelvins(CoolPropPINVOKE.AbstractState_Tmin(swigCPtr));
            }
        }
    }
    public Temperature Tmax()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return Temperature.FromKelvins(CoolPropPINVOKE.AbstractState_Tmax(swigCPtr));
            }
        }
    }
    public Pressure pmax()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return Pressure.From(CoolPropPINVOKE.AbstractState_pmax(swigCPtr), PressureUnit.Pascal);
            }
        }
    }
    public Temperature TCritical()
    {
        lock (lockObj)
        {

            if (CoolPropPINVOKE.AbstractState_T_critical(swigCPtr) != 0)
                return Temperature.FromKelvins(CoolPropPINVOKE.AbstractState_T_critical(swigCPtr));
            else
            {
                Debug.Print("It could not return T_critical!");
                return Tmax(); //Workaround for when T_critical does not get returned by coolprop
            }
        }
    }
    public Pressure p_critical()
    {
        lock (lockObj)
        {

            if (CoolPropPINVOKE.AbstractState_p_critical(swigCPtr) != 0)
            {
                //return Pressure.FromPascal(CoolPropPINVOKE.AbstractState_p_critical(swigCPtr));
                return Pressure.From(CoolPropPINVOKE.AbstractState_p_critical(swigCPtr), PressureUnit.Pascal);
            }
            else
            {
                Debug.Print("It could not return p_critical!");
                return pmax(); //Workaround for when p_critical does not get returned by coolprop
            }
        }
    }
    public Pressure p_triple()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return Pressure.From(CoolPropPINVOKE.AbstractState_p_triple(swigCPtr), PressureUnit.Pascal);
            }
        }
    }

    public phases phase()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return (phases)CoolPropPINVOKE.AbstractState_phase(swigCPtr);
            }
        }
    }
    public string name()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return CoolPropPINVOKE.AbstractState_name(swigCPtr);
            }
        }
    }
    public double keyed_output(parameters key)
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                var test = CoolPropPINVOKE.AbstractState_keyed_output(swigCPtr, (int)key);
                return test;
            }
        }
    }
    public Temperature T()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return Temperature.FromKelvins(CoolPropPINVOKE.AbstractState_T(swigCPtr));
            }
        }
    }
    public Density rhomass()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return Density.FromKilogramPerCubicMeter(CoolPropPINVOKE.AbstractState_rhomass(swigCPtr));
            }
        }
    }

    public double rhomolar()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return CoolPropPINVOKE.AbstractState_rhomolar(swigCPtr);
            }
        }
    }


    public Pressure p()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return Pressure.From(CoolPropPINVOKE.AbstractState_p(swigCPtr), PressureUnit.Pascal);
            }
        }
    }

    public double Tau()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_tau(swigCPtr);
            }
        }
    }

    public double Delta()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_delta(swigCPtr);
            }
        }
    }


    public double Alpha0()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_alpha0(swigCPtr);
            }
        }
    }



    public double AlphaR()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_alphar(swigCPtr);
            }
        }
    }

    public double AlphaR_dDelta()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_dalphar_dDelta(swigCPtr);
            }
        }
    }

    public double AlphaR_dTau()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_dalphar_dTau(swigCPtr);
            }
        }
    }

    public double Alpha0_dTau()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return 0;
                //return CoolPropPINVOKE.AbstractState_dalpha0_dTau(swigCPtr);
            }
        }
    }



    public double Q()
    {

        lock (lockObj)
        {
            lock (lockObj)
            {
                ClearPending();
                return CoolPropPINVOKE.AbstractState_Q(swigCPtr);
            }
        }
    }

    public MolarMass molar_mass()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return MolarMass.FromKilogramPerMole(CoolPropPINVOKE.AbstractState_molar_mass(swigCPtr));
            }
        }
    }
    public double compressibility_factor()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return CoolPropPINVOKE.AbstractState_compressibility_factor(swigCPtr);
            }
        }
    }

    public SpecificEnergy hmass()
    {
        lock (lockObj)
        {

            lock (lockObj)
            {
                ClearPending();
                return SpecificEnergy.FromJoulePerKilogram(CoolPropPINVOKE.AbstractState_hmass(swigCPtr));
            }
        }
    }
    public SpecificEntropy smass()
    {
        lock (lockObj)
        {
            ClearPending();
            return SpecificEntropy.FromJoulePerKilogramKelvin(CoolPropPINVOKE.AbstractState_smass(swigCPtr));
        }
    }
    public SpecificEnergy umass()
    {
        lock (lockObj)
        {
            ClearPending();
            return SpecificEnergy.FromJoulePerKilogram(CoolPropPINVOKE.AbstractState_umass(swigCPtr));
        }
    }

    public double umolar()
    {
        lock (lockObj)
        {
            ClearPending();
            return 0;
            //return CoolPropPINVOKE.AbstractState_umolar(swigCPtr);
        }
    }

    public double fugacity_coefficient()
    {
        lock (lockObj)
        {
            ClearPending();
            //return CoolPropPINVOKE.AbstractState_fugacity_coefficient(swigCPtr,(uint)0);
            return 0;
        }
    }

    public double fugacity()
    {
        lock (lockObj)
        {
            ClearPending();
            //return CoolPropPINVOKE.AbstractState_fugacity(swigCPtr, (uint)0);
            return 0;
        }
    }
    public double gibbsmolar()
    {
        lock (lockObj)
        {
            ClearPending();
            return 0;
            //return CoolPropPINVOKE.AbstractState_gibbsmolar(swigCPtr);
        }
    }

    public double gibbsmolar_excess()
    {
        lock (lockObj)
        {
            ClearPending();
            return 0;
            //return CoolPropPINVOKE.AbstractState_gibbsmolar_excess(swigCPtr);
        }
    }

    public SpecificEntropy cpmass()
    {
        lock (lockObj)
        {
            ClearPending();
            return SpecificEntropy.FromJoulePerKilogramKelvin(CoolPropPINVOKE.AbstractState_cpmass(swigCPtr));
        }
    }
    public SpecificEntropy cvmass()
    {
        lock (lockObj)
        {
            ClearPending();
            return SpecificEntropy.FromJoulePerKilogramKelvin(CoolPropPINVOKE.AbstractState_cvmass(swigCPtr));
        }
    }

    public Speed speed_sound()
    {
        lock (lockObj)
        {
            if (Q() is not (>=0 and <=1))
            {
                ClearPending();
                return Speed.FromMeterPerSecond(CoolPropPINVOKE.AbstractState_speed_sound(swigCPtr));
            }

            return Speed.Zero;
        }
    }

    //public PhaseEnvelopeData get_phase_envelope_data()
    //{
    //    PhaseEnvelopeData ret = new PhaseEnvelopeData(CoolPropPINVOKE.AbstractState_get_phase_envelope_data(swigCPtr), false);
    //    if (CoolPropPINVOKE.SWIGPendingException.Pending) throw CoolPropPINVOKE.SWIGPendingException.Retrieve();
    //    return ret;
    //}

    public DynamicViscosity viscosity()
    {
        lock (lockObj)
        {

            double localVis = 0;

            ClearPending();
            localVis = CoolPropPINVOKE.AbstractState_viscosity(swigCPtr);

            if (double.IsNaN(localVis) || localVis < (double)decimal.MinValue || localVis > (double)decimal.MaxValue)
                return DynamicViscosity.Zero;
            else
                return DynamicViscosity.FromPascalSecond(localVis);

        }
    }

    public ThermalConductivity conductivity()
    {
        lock (lockObj)
        {

            try
            {
                ClearPending();
                return ThermalConductivity.FromWattPerMeterKelvin(CoolPropPINVOKE.AbstractState_conductivity(swigCPtr));
            }
            catch (ArgumentException)
            {
                //NaN error
                return ThermalConductivity.Zero;
            }
        }
    }
    public ForcePerLength surface_tension()
    {
        lock (lockObj)
        {

            if (Q() is>0 and <1)
            {
                ClearPending();
                return ForcePerLength.FromNewtonPerMeter(CoolPropPINVOKE.AbstractState_surface_tension(swigCPtr));
            }

            return ForcePerLength.Zero;

        }
    }
    public double Prandtl()
    {
        lock (lockObj)
        {

            double localPrandtl = 0;

            ClearPending();
            localPrandtl = CoolPropPINVOKE.AbstractState_Prandtl(swigCPtr);

            if (double.IsNaN(localPrandtl))
                return 0;
            else
                return localPrandtl;

        }
    }
}
