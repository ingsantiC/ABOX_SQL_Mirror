namespace Adapting.Document.Tests.Workflow.Guards
{
    using System;
    using System.Collections.Generic;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Workflow.Guards;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Document.Domain;

    [TestFixture]
    public class CompareMetadataValueGuardFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        private CompareMetadataValueGuard Guard;

        private IList<WorkflowGuardParam> GuardParams { get; set; }

        private WorkflowGuardParam FieldCodeParam { get; set; }
        private WorkflowGuardParam FieldValueParam { get; set; }
        private WorkflowGuardParam OperatorParam { get; set; }

        private WorkflowGuardParam FieldCodeParam2 { get; set; }
        private WorkflowGuardParam FieldValueParam2 { get; set; }
        private WorkflowGuardParam OperatorParam2 { get; set; }

        private WorkflowContextBase Context { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IUserService UserService { get; set; }        

        [SetUp]
        public void Init()
        {
            Mocks = new MockRepository();

            Container = new WindsorContainer(new XmlInterpreter());

            UserService = Mocks.StrictMock<IUserService>();
            Container.Kernel.Register(Component.For<IUserService>().Instance(this.UserService));

            CustomFieldService = Mocks.StrictMock<ICustomFieldService>();
            Container.Kernel.Register(Component.For<ICustomFieldService>().Instance(this.CustomFieldService));

            WorkflowService = Mocks.StrictMock<IWorkflowService>();
            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));          


            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(CompareMetadataValueGuard)).Named("CompareMetadataValueGuard"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);

            Guard = new CompareMetadataValueGuard();

            GuardParams = new List<WorkflowGuardParam>();

            Context = new WorkflowContextBase("Pending", "Approve", null, null,null)
            {
                Comments = new CultureString("es-ES", string.Empty) 
            };

            FieldCodeParam = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, null);
            FieldValueParam = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, null);
            OperatorParam = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, null);


            FieldCodeParam2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, null);
            FieldValueParam2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, null);
            OperatorParam2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, null);

            CreateTestData();
        }

        private void CreateTestData()
        {
            var decimalField = new DecimalField { Code = "decimalField", Name = new CultureString("es-ES", "decimalField") };
            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };
            var intField = new IntField { Code = "intField", Name = new CultureString("es-ES", "intField") };
            var memoField = new MemoField { Code = "memoField", Name = new CultureString("es-ES", "memoField") };
            var dateField = new DateField { Code = "dateField", Name = new CultureString("es-ES", "dateField") };
            var boolField = new BooleanField { Code = "boolField", Name = new CultureString("es-ES", "boolField") };
            var listField = new ListField { Code = "listField", Name = new CultureString("es-ES", "listField") };
            

            var schema = new Schema { Name = new CultureString("es", "Facturación"), Code = "fact" };
            schema.Fields.Add(decimalField);
            schema.Fields.Add(stringField);
            schema.Fields.Add(dateField);
            schema.Fields.Add(intField);
            schema.Fields.Add(memoField);
            schema.Fields.Add(boolField);
            schema.Fields.Add(listField);

            var documentType = new DocumentType { Code = "docType1", Name = new CultureString("es", "Factura") };
            documentType.Schemas.Add(schema);

            var document = new Document { Code = "DOC1", EntityType = documentType, DateCreated = new DateTime(2011, 10, 01), DateModified = new DateTime(2011, 11, 01), Author = "cmillan", Title = new CultureString("es", "Factura digitalizada 1234")};

            var fieldValue1 = new FieldValue { Field = decimalField, Value = "7,5" };
            var fieldValue2 = new FieldValue { Field = stringField, Value = "cadena" };
            var fieldValue3 = new FieldValue { Field = dateField, Value = "10/04/10" };
            var fieldValue4 = new FieldValue { Field = intField, Value = "254" };
            var fieldValue5 = new FieldValue { Field = memoField, Value = "texto largo" };
            var fieldValue6 = new FieldValue { Field = boolField, Value = "true" };
            var fieldValue7 = new FieldValue { Field = listField, Value = "Valencia" };

            document.FieldValues.Add(fieldValue1);
            document.FieldValues.Add(fieldValue2);
            document.FieldValues.Add(fieldValue3);
            document.FieldValues.Add(fieldValue4);
            document.FieldValues.Add(fieldValue5);
            document.FieldValues.Add(fieldValue6);
            document.FieldValues.Add(fieldValue7);

            Context.Content = document;
        }

        [Test]
        public void Execute_IsEqualTo_True()
        {            
            GuardParams.Clear();

            FieldValueParam.Value = "cadena";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }              
        }

        [Test]
        public void Execute_IsNotEqualTo_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "cadenaDiferente";
            OperatorParam.Value = Operator.NotEqual.ToString();

            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_IsEqualToTrueWithTrueBooleanField_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "true";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "boolField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            } 
        }

        [Test]
        public void Execute_IsEqualToFalseWithTrueBooleanField_False()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "false";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "boolField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            } 
        }

        [Test]
        public void Execute_IsEqualTo_False()
        {
            GuardParams.Clear();
            
            OperatorParam.Value = Operator.Equal.ToString();
            GuardParams.Add(OperatorParam);

            // string field
            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            FieldValueParam.Value = "cadenas";
            GuardParams.Add(FieldValueParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                FieldValueParam.Value = string.Empty;


                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                FieldValueParam.Value = null;


                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                // decimal field
                FieldCodeParam.Value = "intField";
                GuardParams.Add(FieldCodeParam);

                FieldValueParam.Value = "351";
                GuardParams.Add(FieldValueParam);


                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                FieldValueParam.Value = null;


                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                // date field
                FieldCodeParam.Value = "dateField";
                GuardParams.Add(FieldCodeParam);

                FieldValueParam.Value = "01/01/2010";
                GuardParams.Add(FieldValueParam);


                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);


                FieldValueParam.Value = null;

                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_Contains_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "den";
            OperatorParam.Value = Operator.Contains.ToString();

            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);            
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();                
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }             
        }

        [Test]
        public void Execute_StartsWith_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "cad";
            OperatorParam.Value = Operator.StartsWith.ToString();

            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }  

        }

        [Test]
        public void Execute_EndsWith_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "ena";
            OperatorParam.Value = Operator.EndsWith.ToString();

            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }                        
        }

        [Test]
        public void Execute_IsLessThat_True()
        {            
                // Campo fecha
                GuardParams.Clear();

                OperatorParam.Value = Operator.Less.ToString();
                GuardParams.Add(OperatorParam);

                FieldValueParam.Value = "10/10/10";
                GuardParams.Add(FieldValueParam);

                FieldCodeParam.Value = "dateField";
                GuardParams.Add(FieldCodeParam);

                using (Mocks.Record())
                {
                    Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
                }
                using (Mocks.Playback())
                {
                    Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);

                    // Campo entero
                    GuardParams.Remove(FieldCodeParam);
                    GuardParams.Remove(FieldValueParam);

                    FieldValueParam.Value = "350";
                    GuardParams.Add(FieldValueParam);

                    FieldCodeParam.Value = "intField";
                    GuardParams.Add(FieldCodeParam);

                    Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
                }

        }

        [Test]
        public void Execute_IsMinorThat_False()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "10/03/10";
            GuardParams.Add(FieldValueParam);

            OperatorParam.Value = Operator.Less.ToString();
            GuardParams.Add(OperatorParam);

            FieldCodeParam.Value = "dateField";
            GuardParams.Add(FieldCodeParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            }  
        }

        [Test]
        public void Execute_IsMajorThat_True()
        {
            // Campo fecha
            GuardParams.Clear();

            OperatorParam.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam);

            FieldValueParam.Value = "05/04/10";
            GuardParams.Add(FieldValueParam);

            FieldCodeParam.Value = "dateField";
            GuardParams.Add(FieldCodeParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(6);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);

                // Campo entero
                GuardParams.Remove(FieldCodeParam);
                GuardParams.Remove(FieldValueParam);

                FieldValueParam.Value = "150";
                GuardParams.Add(FieldValueParam);

                FieldCodeParam.Value = "intField";
                GuardParams.Add(FieldCodeParam);

                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);

                // Campo decimal
                GuardParams.Remove(FieldCodeParam);
                GuardParams.Remove(FieldValueParam);

                FieldValueParam.Value = "2,5";
                GuardParams.Add(FieldValueParam);

                FieldCodeParam.Value = "decimalField";
                GuardParams.Add(FieldCodeParam);
            
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_IsMajorThat_False()
        {
            // Campo fecha
            GuardParams.Clear();

            OperatorParam.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam);

            FieldValueParam.Value = "15/04/10";
            GuardParams.Add(FieldValueParam);

            FieldCodeParam.Value = "dateField";
            GuardParams.Add(FieldCodeParam);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(6);
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);

                // Campo entero
                GuardParams.Remove(FieldCodeParam);
                GuardParams.Remove(FieldValueParam);

                FieldValueParam.Value = "305";
                GuardParams.Add(FieldValueParam);

                FieldCodeParam.Value = "intField";
                GuardParams.Add(FieldCodeParam);

                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);

                // Campo decimal
                GuardParams.Remove(FieldCodeParam);
                GuardParams.Remove(FieldValueParam);

                FieldValueParam.Value = "9,12";
                GuardParams.Add(FieldValueParam);

                FieldCodeParam.Value = "decimalField";
                GuardParams.Add(FieldCodeParam);

                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_TwoSimpleOperationsWithAnd_True()
        {
            // evalua que el metadato "stringField" es igual a "cadena" AND que el metadato "dateField" es mayor al "15/04/10"
            GuardParams.Clear();

            /*** Comparación 1 ***/
            FieldValueParam.Value = "cadena";
            GuardParams.Add(FieldValueParam);

            OperatorParam.Value = Operator.Equal.ToString();
            GuardParams.Add(OperatorParam);

            FieldCodeParam.Value = "stringField"; // True
            GuardParams.Add(FieldCodeParam);
                        
            /*** Operador ***/
            GuardParams.Add(new WorkflowGuardParam(CompareMetadataValueGuardArgs.GlobalOperator, "and"));

            /*** Comparación 2 ***/            
            FieldCodeParam2.Value = "dateField";
            GuardParams.Add(FieldCodeParam2);

            OperatorParam2.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam2);

            FieldValueParam2.Value = "01/04/10"; // True
            GuardParams.Add(FieldValueParam2);            

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }  
        }

        [Test]
        public void Execute_TwoSimpleOperationsWithAnd_False()
        {
            // evalua que el metadato "stringField" es igual a "cadena" AND que el metadato "dateField" es mayor al "15/04/10"
            GuardParams.Clear();

            /*** Comparación 1 ***/
            FieldValueParam.Value = "cadena";
            GuardParams.Add(FieldValueParam);

            OperatorParam.Value = Operator.Equal.ToString();
            GuardParams.Add(OperatorParam);

            FieldCodeParam.Value = "stringField"; // True
            GuardParams.Add(FieldCodeParam);

            /*** Operador ***/
            GuardParams.Add(new WorkflowGuardParam("globalOperator", "and"));

            /*** Comparación 2 ***/
            FieldCodeParam2.Value = "dateField";
            GuardParams.Add(FieldCodeParam2);

            OperatorParam2.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam2);

            FieldValueParam2.Value = "20/04/10"; // Fecha mayor que la esperada: False
            GuardParams.Add(FieldValueParam2);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            }  
        }

        [Test]
        public void Execute_TwoSimpleOperationsWithOr_True()
        {
            // evalua que el metadato "stringField" es igual a "cadena" OR que el metadato "dateField" es mayor al "15/04/10"
            GuardParams.Clear();

            /*** Comparación 1 ***/
            FieldValueParam.Value = "cadena";
            GuardParams.Add(FieldValueParam);

            OperatorParam.Value = Operator.Equal.ToString();
            GuardParams.Add(OperatorParam);

            FieldCodeParam.Value = "stringField"; // True
            GuardParams.Add(FieldCodeParam);

            /*** Operador ***/
            GuardParams.Add(new WorkflowGuardParam("globalOperator", "or"));

            /*** Comparación 2 ***/
            FieldCodeParam2.Value = "dateField";
            GuardParams.Add(FieldCodeParam2);

            OperatorParam2.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam2);

            FieldValueParam2.Value = "20/04/10"; // Fecha mayor que la esperada: False
            GuardParams.Add(FieldValueParam2);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }  
        }

        [Test]
        public void Execute_TwoSimpleOperationsWithAnd_False_AndReturnTwoErrorMessages()
        {
            // evalua que el metadato "stringField" es igual a "cadena" AND que el metadato "dateField" es mayor al "15/04/10"
            GuardParams.Clear();

            /*** Comparación 1 ***/
            FieldValueParam.Value = "xxxyyy";
            GuardParams.Add(FieldValueParam);

            OperatorParam.Value = Operator.Equal.ToString();
            GuardParams.Add(OperatorParam);

            FieldCodeParam.Value = "stringField"; // False
            GuardParams.Add(FieldCodeParam);

            /*** Operador ***/
            GuardParams.Add(new WorkflowGuardParam("globalOperator", "and"));

            /*** Comparación 2 ***/
            FieldCodeParam2.Value = "dateField";
            GuardParams.Add(FieldCodeParam2);

            OperatorParam2.Value = Operator.Greater.ToString();
            GuardParams.Add(OperatorParam2);

            FieldValueParam2.Value = "20/04/10"; // Fecha mayor que la esperada: False
            GuardParams.Add(FieldValueParam2);

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
            }
            using (Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);
            }  
        }

        [Test]
        public void Validate_CompareMetadataValueOneOperation_True()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam("fieldCode", "stringField");
            var fieldValue = new WorkflowGuardParam("fieldValue", "102");
            var comparator = new WorkflowGuardParam("operator", Operator.Contains.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { fieldCode, fieldValue, comparator });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField);
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsTrue(result.IsSuccess);
                Assert.IsNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_MissingFieldCodeParam_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldValue = new WorkflowGuardParam("fieldValue", "102");
            var comparator = new WorkflowGuardParam("operator", Operator.Contains.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                      new List<WorkflowGuardParam> { fieldValue, comparator });

            using (Mocks.Record())
            {
                //Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_MissingFieldValueParam_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam("fieldCode", "01234");
            var comparator = new WorkflowGuardParam("operator", Operator.Contains.ToString());
        
            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                      new List<WorkflowGuardParam> { fieldCode, comparator });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false);
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField);
            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_MissingOperatorParam_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam("fieldCode", "01234");
            var fieldValue = new WorkflowGuardParam("fieldValue", "102");

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                      new List<WorkflowGuardParam> { fieldCode, fieldValue });

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_OperatorValueNullOrEmpty_False()
        {
            var action = new CompareMetadataValueGuard();

            var comparator = new WorkflowGuardParam("operator", string.Empty);

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { comparator });

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_FieldCodeValueNullOrEmpty_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam("fieldCode", string.Empty);

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { fieldCode });

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_FieldValueValueNullOrEmpty_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldValue = new WorkflowGuardParam("fieldValue", string.Empty);

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { fieldValue });

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);       
        }

        [Test]
        public void Validate_FieldCodeNotExists_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode,"01234");

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { fieldCode });

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(false);
                Expect.Call(WorkflowService.IsWorkflowKeyword("01234")).IgnoreArguments().Return(false);

            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);      
            }
        }

        [Test]
        public void Validate_FieldIsNotComparable_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "imageField");
            var fieldValue = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "102");
            var comparator = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.Contains.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null,
                                                  new List<WorkflowGuardParam> { fieldCode, fieldValue, comparator });

            var imageField = new ImageField { Code = "imageField", Name = new CultureString("es-ES", "iamgeField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(imageField);
                Expect.Call(WorkflowService.IsWorkflowKeyword("imageField")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }


        [Test]
        public void Validate_CompareMetadataValueTwoOperations_True()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "102");
            var comparator1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.Contains.ToString());

            var globalOperator = new WorkflowGuardParam("globalOperator", "and");

            var fieldCode2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "105");
            var comparator2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.StartsWith.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null, new List<WorkflowGuardParam> { fieldCode1, fieldValue1, comparator1, globalOperator, fieldCode2, fieldValue2, comparator2 });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true).Repeat.Twice();
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField).Repeat.Twice();
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false).Repeat.Any();
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsTrue(result.IsSuccess);
                Assert.IsNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_TwoSimpleOperationsWithIncorrectGlobalOperator_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "102");
            var comparator1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.Contains.ToString());

            var globalOperator = new WorkflowGuardParam(CompareMetadataValueGuardArgs.GlobalOperator, "xor");

            var fieldCode2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "105");
            var comparator2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.StartsWith.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null, new List<WorkflowGuardParam> { fieldCode1, fieldValue1, comparator1, globalOperator, fieldCode2, fieldValue2, comparator2 });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField);
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false).Repeat.Any();
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_TwoSimpleOperationsWithMissingFieldCode2_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "102");
            var comparator1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.Contains.ToString());

            var globalOperator = new WorkflowGuardParam(CompareMetadataValueGuardArgs.GlobalOperator, "or");

            var fieldValue2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "105");
            var comparator2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.StartsWith.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null, new List<WorkflowGuardParam> { fieldCode1, fieldValue1, comparator1, globalOperator, fieldValue2, comparator2 });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField);
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false).Repeat.Any();
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_ThreeSimpleOperationsWithMissingFieldValue3_False()
        {
            var action = new CompareMetadataValueGuard();

            var fieldCode1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "cadena");
            var comparator1 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.Contains.ToString());

            var globalOperator = new WorkflowGuardParam(CompareMetadataValueGuardArgs.GlobalOperator, "or");

            var fieldCode2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var fieldValue2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldValue, "cadena");
            var comparator2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.StartsWith.ToString());

            var globalOperator2 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.GlobalOperator, "and");

            var fieldCode3 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.FieldCode, "stringField");
            var comparator3 = new WorkflowGuardParam(CompareMetadataValueGuardArgs.Operator, Operator.EndsWith.ToString());

            var workflowGuard = new WorkflowGuard("CompareMetadataValue", null, null, new List<WorkflowGuardParam> { fieldCode1, fieldValue1, comparator1, globalOperator, fieldCode2, fieldValue2, comparator2, globalOperator2, fieldCode3, comparator3 });

            var stringField = new StringField { Code = "stringField", Name = new CultureString("es-ES", "stringField") };

            using (Mocks.Record())
            {
                Expect.Call(CustomFieldService.ExistsField(string.Empty)).IgnoreArguments().Return(true).Repeat.Times(3);
                Expect.Call(CustomFieldService.GetField(string.Empty)).IgnoreArguments().Return(stringField).Repeat.Times(3);
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).IgnoreArguments().Return(false).Repeat.Any();
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowGuard);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Execute_IsEqualToWithKeywordCurrentDocumentCode_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "DOC1";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "[CurrentDocumentCode]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "DOC1"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentCode]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("DOC1")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            } 
        }

        [Test]
        public void Execute_ContainsWithKeywordCurrentDocumentTitle_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "digitalizada";
            OperatorParam.Value = Operator.Contains.ToString();

            FieldCodeParam.Value = "[CurrentDocumentTitle]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "Factura digitalizada"
            };
            
            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentTitle]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("digitalizada")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }              
        }

        [Test]
        public void Execute_GreaterWithKeywordCurrentDate_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "10/10/2011";
            OperatorParam.Value = Operator.Greater.ToString();

            FieldCodeParam.Value = "[CurrentDate]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.Date, string.Empty, string.Empty)
            {
                Value = "10/10/2012"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDate]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("10/10/2011")).Return(false);            
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            } 
        }

        [Test]
        public void Execute_ContainsWithKeywordCurrentDocumentTypeCodeInTarget_True()
        {
            GuardParams.Clear();

            // Operando 1
            FieldCodeParam.Value = "stringField";
            GuardParams.Add(FieldCodeParam);
            
            // Operando 2
            FieldValueParam.Value = "[CurrentDocumentTypeCode]"; //docType1
            OperatorParam.Value = Operator.Contains.ToString();            

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "cad" //"docType112"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentTypeCode]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("stringField")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }   
        }

        [Test]
        public void Execute_ContainsWithKeywordCurrentDocumentTypeCodeInSource_True()
        {
            GuardParams.Clear();

            // Operando 1 (source)
            FieldCodeParam.Value = "[CurrentDocumentTypeCode]";
            GuardParams.Add(FieldCodeParam);

            // Operando 2 (target)
            FieldValueParam.Value = "cad"; //docType1
            OperatorParam.Value = Operator.Contains.ToString();

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "cadena" //"docType112"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentTypeCode]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("cad")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_EqualWithKeywordCurrentDocumentAuthor_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "cmillan";
            OperatorParam.Value = Operator.Contains.ToString();

            FieldCodeParam.Value = "[CurrentDocumentAuthor]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "cmillannav"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentAuthor]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("cmillan")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_IsLessKeywordCurrentDocumentDateCreatedThanTheValue_True()
        {
            GuardParams.Clear();

            Context.Content.DateCreated = new DateTime(2011, 01, 01);

            FieldValueParam.Value = "01/01/2012";
            OperatorParam.Value = Operator.Less.ToString();

            FieldCodeParam.Value = "[CurrentDocumentDateCreated]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.Date, string.Empty, string.Empty)
            {
                Value = "01/10/2011"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentDateCreated]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("01/01/2012")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_IsGreaterKeywordCurrentDocumentDateModifiedThanTheValue_True()
        {
            GuardParams.Clear();

            Context.Content.DateModified = new DateTime(2011, 12, 03);

            FieldValueParam.Value = "02/12/2011";
            OperatorParam.Value = Operator.Greater.ToString();

            FieldCodeParam.Value = "[CurrentDocumentDateModified]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.Date, string.Empty, string.Empty)
            {
                Value = "01/10/2012"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentDateModified]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("02/12/2011")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_IsGreaterKeywordCurrentCaseFolderDateModifiedThanTheValue_True()
        {
            GuardParams.Clear();

            var caseFolder = new CaseFolder() {Code = "1234", DateModified = new DateTime(2011, 12, 03)};

            Context.Content = caseFolder;

            FieldValueParam.Value = "02/12/2011";
            OperatorParam.Value = Operator.Greater.ToString();

            FieldCodeParam.Value = "[CurrentDocumentDateModified]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.Date, string.Empty, string.Empty)
                                      {
                                          Value = "20/12/2011"  
                                      };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentDateModified]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("02/12/2011")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }            
        }

        [Test]
        public void Execute_EqualsWithKeywordCurrentDocumentCode_False()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "01.02.03";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "[CurrentDocumentCode]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
                                      {
                                          Value = "01.01.01"
                                      };

            using(Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentCode]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("01.02.03")).Return(false);
            }
            using(Mocks.Playback())
            {
                Assert.IsFalse(Guard.Execute(Context, GuardParams).IsSuccess);    
            }            
        }

        [Test]
        public void Execute_EqualsWithKeywordCurrentDocumentCode_True()
        {
            GuardParams.Clear();

            FieldValueParam.Value = "01.02.03";
            OperatorParam.Value = Operator.Equal.ToString();

            FieldCodeParam.Value = "[CurrentDocumentCode]";
            GuardParams.Add(FieldCodeParam);

            GuardParams.Add(FieldValueParam);
            GuardParams.Add(OperatorParam);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
                                      {
                                          Value = "01.02.03"
                                      };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentCode]")).Return(true);
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword);
                Expect.Call(WorkflowService.IsWorkflowKeyword("01.02.03")).Return(false);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }
        }

        [Test]
        public void Execute_ContainsOrStartWithKeywordCurrentDocumentCodeUsingGlobalOperator_False()
        {
            GuardParams.Clear();

            /*** Comparación 1 ***/
            FieldValueParam.Value = "1234";
            GuardParams.Add(FieldValueParam);

            FieldCodeParam.Value = "[CurrentDocumentCode]";
            GuardParams.Add(FieldCodeParam);            

            OperatorParam.Value = Operator.Contains.ToString();
            GuardParams.Add(OperatorParam);

            /*** Operador ***/
            GuardParams.Add(new WorkflowGuardParam("globalOperator", "or"));

            /*** Comparación 2 ***/
            FieldValueParam2.Value = "1234"; 
            GuardParams.Add(FieldValueParam2);

            OperatorParam2.Value = Operator.StartsWith.ToString();
            GuardParams.Add(OperatorParam2);

            FieldCodeParam2.Value = "[CurrentDocumentCode]";
            GuardParams.Add(FieldCodeParam2);

            var workflowKeyword = new WorkflowKeyword(FieldType.String, string.Empty, string.Empty)
            {
                Value = "012345"
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("[CurrentDocumentCode]")).Return(true).Repeat.Twice();
                Expect.Call(WorkflowService.GetWorkflowKeyword(null, null)).IgnoreArguments().Return(workflowKeyword).Repeat.Twice();
                Expect.Call(WorkflowService.IsWorkflowKeyword("1234")).Return(false).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(Guard.Execute(Context, GuardParams).IsSuccess);
            }            
        }               

        private enum Operator
        {
            Equal,
            NotEqual,
            Less,
            Greater,
            LessOrEqual,
            GreaterOrEqual,
            StartsWith,
            EndsWith,
            Contains
        }
    }    
}
