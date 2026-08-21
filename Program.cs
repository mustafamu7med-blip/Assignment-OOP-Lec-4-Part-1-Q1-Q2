namespace Assignment_OOP_Lec_4_Part_1_Q1_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1)

            //A)Hiding implementation details, showing only essential features. Achieved via abstract classes/interfaces. Focuses on what an object does, not how.

            /*B) 1) It manages complexity by exposing only essentials.
                 2) It enables the other pillars (inheritance and polymorphism depend on abstract interfaces).
                 3) It defines contracts — what must be done, not how.
                 4) It improves maintainability — implementation can change without breaking dependent code.
            */

            #endregion

            #region Q2)

            //A)                        Abstract Class                                           Interface

            //Methods          Can Have Abstract & Concrete Methods                    Can Have Default & Static Method

            //Fields                    Can Have Field                                Cannot Have Field (Only Constants)

            /*Access              Can Use Any Access Modifier                           Members Are Public By Default
            Modifiers*/                                     

            //Inheritance       A Class Can Inherit One Abstract Class              A Class Can Implement Multiple Iterfaces

            //Constructor             Can Have Constructors                                 Cannot Have Constructors

            //Purpose         Provide Base Functionality & Common Behavior              Define A Contract (Capability)


            //B)
            /* Use an Interface when:

               1) Unrelated classes need to share the same capability.
               2) You need multiple inheritance of behavior.
               3) You only want to define a contract with no shared implementation.
               4) You want maximum flexibility/loose coupling between components.

             * Use an Abstract Class instead when:

               1) Classes share common state or code (not just method signatures).
               2) You want to provide a default implementation that subclasses can override.

             */

            //C)
                //Multiple abstract classes: No — C# only allow single inheritance, so a class can extend only one abstract class.

                //Multiple interfaces: Yes — a class can implement multiple interfaces, since interfaces just define contracts, not shared state.

            #endregion
        }
    }
}
