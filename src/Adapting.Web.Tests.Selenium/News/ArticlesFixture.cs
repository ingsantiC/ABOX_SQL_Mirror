using System.Diagnostics;

namespace Adapting.Selenium.Test.News
{
    using NUnit.Framework;

    [TestFixture]
    public class ArticlesFixture : BaseTest
    {
        private void CreateArticle()
        {
            Browser.Open("/Articles/List");
            Browser.Click("link=Añadir noticia");
            Browser.WaitForPageToLoad("3000");

            Browser.Type("//input[@id='title']", "Noticia prueba selenium");
            Browser.Type("summary", "Subtitulo de la noticia de selenium");
            Browser.Type("expirationDate", "05/01/2009");
            Browser.Type("publishDate", "15/01/2009");
            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");
        }
        
        [Test]
        public void CreateArticleUseCase()
        {
            LogOnAsAdministrator();
            Browser.Open("/Articles/List");
            HasServerErrorOcurred();

            Browser.Click("link=Añadir noticia");
            Browser.WaitForPageToLoad("3000");
            HasServerErrorOcurred();

            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();

            Assert.IsTrue(Browser.IsTextPresent("Los datos introducidos no son correctos."));
            Assert.IsTrue(Browser.IsTextPresent("Debe seleccionar al menos un elemento"));
            Assert.IsTrue(Browser.IsTextPresent("El campo es obligatorio"));

            Browser.Click("//input[contains(@id,'categoryId')]");
            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("Los datos introducidos no son correctos."));
            Assert.IsTrue(Browser.IsTextPresent("El campo es obligatorio"));

            Browser.Type("//input[@id='title']", "Noticia prueba selenium");
            Browser.Type("summary", "Subtitulo de la noticia de selenium");
            Browser.Type("expirationDate", "05/01/2009");
            Browser.Type("publishDate", "15/01/2009");
            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("Los datos introducidos no son correctos."));
            Assert.IsTrue(Browser.IsTextPresent("La fecha de caducidad debe ser posterior a la fecha de publicación")
                , "No se validaron correctamente las fechas.");

            Browser.Type("publishDate", "15/01/2009");
            Browser.Type("expirationDate", "25/01/2009");
            Browser.Type("body", "Contenido de la noticia de selenium");
            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("Alta realizada con éxito."), "Algun error porque el alta no ha sido exitosa");
        }

        [Test]
        public void EditArticleUseCase()
        {
            LogOnAsAdministrator();

            Browser.Open("/Articles/ListPublished");
            HasServerErrorOcurred();

            if (!Browser.IsTextPresent("Noticia prueba selenium"))
            {
                CreateArticle();
            }

            Assert.IsTrue(Browser.IsTextPresent("Noticia prueba selenium"),
                          "No se puede ejecutar el test porque no existe la noticia de prueba de selenium");

            Browser.Click("link=Noticia prueba selenium");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.AreEqual("Home > Noticias :: Ver", Browser.GetText("//div[@id='Crastrodemigas']"));
            Assert.AreEqual("Noticia prueba selenium", Browser.GetText("//div[@id='Ctextocontenido']/table/tbody/tr[2]/td[2]"));

            Browser.Click("link=Editar");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.AreEqual("Home > Noticias :: Edición", Browser.GetText("//div[@id='Crastrodemigas']"),
                            "No se encuentra en el formulario de edición de noticias");

            Browser.Type("title", "Cambio noticia prueba selenium");
            Browser.Submit("form");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("Actualización realizada con éxito."),
                          "Algun error porque el alta no ha sido exitosa");
            Assert.AreEqual("Cambio noticia prueba selenium", Browser.GetText("//div[@id='Ctextocontenido']/table/tbody/tr[2]/td[2]"), "No cambio correctamente el titulo de la noticia");

        }

        [Test]
        public void SearchArticleUseCase()
        {
            Browser.Open("/Articles/ListPublished");
            Browser.WaitForPageToLoad("3000");
            HasServerErrorOcurred();

            ValidateLocation("Home > Noticias :: Publicadas");

            Browser.Type("searchStartDate", "15/12/2008");
            Browser.Type("searchEndDate", "10/12/2008");
            Browser.Click("Search");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("Los datos introducidos no son correctos."));
            Assert.IsTrue(Browser.IsTextPresent("La fecha de inicio debe ser menor que la fecha de fin."), "No se validaron correctamente las fechas.");

            Browser.Type("searchStartDate", "15/12/2008");
            Browser.Type("searchEndDate", "31/12/2008");
            Browser.Click("Search");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("ADAPTING PARTICIPA EN DOCUBARCELONA 2008"), "No se encontró la noticia, revisar la búsqueda.");

            Browser.Select("searchCategory", "label=Categoría 2");
            Browser.Click("Search");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();
            Assert.IsTrue(Browser.IsTextPresent("No tiene Noticias en el sistema"), "Con los datos iníciales no debería existir noticias en el sistema, revisar funcionamiento.");

            Browser.Select("searchCategory", "label=Todas las categorías...");
            Browser.Type("searchStartDate", "01/01/2008");
            Browser.Type("searchEndDate", "31/12/2009");
            Browser.Type("searchString", "ADAPTING");
            Browser.Click("Search");
            Browser.WaitForPageToLoad("3000");

            HasServerErrorOcurred();

            if (!Browser.IsTextPresent("ADAPTING PARTICIPA EN DOCUBARCELONA 2008") && !Browser.IsTextPresent("ADAPTING PARTICIPÓ EN DOCUMATION 2008"))
            {
                Assert.IsTrue(false, "Con los datos iníciales el resultado de la búsqueda  con el texto ‘ADAPTING’, deberían salir las dos noticias.");
            }
        }

        [Test]
        public void DeleteArticleUseCase()
        {
            LogOnAsAdministrator();
            Browser.Open("/Articles/List");
            HasServerErrorOcurred();

            if (!Browser.IsTextPresent("Noticia prueba selenium"))
            {
                CreateArticle();
            }

            Assert.IsTrue(Browser.IsTextPresent("Noticia prueba selenium"), "El artículo no está dada de alta en el sistema, ejecute primero el test de crear artículo");

            Browser.Click("//div[@id='Ctextocontenido']/table/tbody/tr[3]/td[3]/a[3]/img");

            Assert.IsTrue(Browser.IsTextPresent("Los datos se borraron con éxito"));
        }
    }
}
