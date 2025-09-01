using CVMC.AUD.Contracts.DTO.Files;
using CVMC.AUD.Contracts.Enumerables;
using CVMC.AUD.Services;
using CVMC.AUD.WebApi;
using CVMC.AUD.WebApi.Filters;
using CVMC.AUD.WebApiRest.Managers;
using CVMC.SAD.Auth.Contracts.Domain.Users;
using CVMC.SAD.Auth.Services;
using CVMC.SAD.ExceptionHandler.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using static CVMC.SAD.Auth.Contracts.Enums.Systems;

namespace CVMC.AUD.WebApiRest.Controllers
{
    [ControllerActionFilter]
    public class FileController : ApiController
    {
        private readonly IFileManager _fileManager;
        private readonly IServiceFile _serviceFile;
        public FileController(IFileManager fileManager, IServiceFile serviceFile)
        {
            _fileManager = fileManager;
            _serviceFile = serviceFile;
        }

        /// <summary>
        /// Obtener los ficheros de una instancia concreta
        /// </summary>
        /// <param name="code">Código de la instancia</param>
        /// <param name="type">Tipo de la Instancia</param>
        /// <param name="provider">Identificador adicional</param>
        /// <returns>Ficheros</returns>
        [HttpGet]
        [Route("Files/Instance/{code}")]
        public IHttpActionResult GetFilesByInstanceCode(string code, bool isRegistered, string type = null)
        {
            try
            {
                if (code == "null") code = null;
                if (type == "null") type = null;
                //if (isRegistered == "null") isRegistered = null;                


                return Ok(_serviceFile.GetAllFiles(code, isRegistered, type ));
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }
        /// <summary>
        /// Mismo método que el anterior, pero code por param
        /// </summary>
        /// <param name="code"></param>
        /// <param name="type"></param>
        /// <param name="isRegistered"></param>        
        /// <returns></returns>
        [HttpGet]
        [Route("Files/Instance/CodeByParam")]
        public IHttpActionResult GetFilesByInstanceCodeByParam(string code, bool isRegistered, string type = null)
        {
            try
            {
                if (code == "null") code = null;
                if (type == "null") type = null;
                //if (isRegistered == "null") isRegistered = null;


                return Ok(_serviceFile.GetAllFiles(code, isRegistered, type));
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }

        [HttpGet]
        [Route("Files/{code}")]
        public HttpResponseMessage GetFileByCode(string code)
        {
            try
            {
                //Obtenemos el fichero de BD, para sacar su ruta.
                FilePrivateDTO file = _serviceFile.GetPrivateFile(code);

                if (file == null) throw new Exception("Fichero no encontrado.");

                return FileManager.FileAsAttachment(file);

            }
            catch (IException exception)
            {
                return new HttpResponseMessage(exception.GetHttpStatusCode());
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }


        [HttpPost]
        [Route("Files/{instanceCode}")]
        public async Task<IHttpActionResult> UploadFile(string instanceCode, string instanceType, string endPath = null)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.WRITE, HttpContext.Current.Request,false);

                string notes =HttpContext.Current.Request.Params["notes"];
                if (notes == "null") notes = null;
                if (endPath == "null") endPath = null;

                string parameters = HttpContext.Current.Request.Params["parameters"];
                string subtype= HttpContext.Current.Request.Params["subtype"];
                string isRegisteredString = HttpContext.Current.Request.Params["isRegistered"];
                bool isRegistered = bool.Parse(isRegisteredString);

                JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                string[] paramsArray = json_serializer.Deserialize<string[]>(parameters);

                if (Request.Content.IsMimeMultipartContent("form-data"))
                {
                    return Ok(await _fileManager.SaveFile(user,Request, instanceCode, instanceType, paramsArray, isRegistered, notes, subtype, endPath));
                }
                else
                    return null;
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }
        /// <summary>
        /// Mismo método que el anterior, pero con code por param
        /// </summary>
        /// <param name="instanceCode"></param>
        /// <param name="instanceType"></param>
        /// <param name="endPath"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Files")]
        public async Task<IHttpActionResult> UploadFileCodeByParam(string instanceCode, string instanceType, string endPath = null)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.WRITE, HttpContext.Current.Request,false);

                string notes = HttpContext.Current.Request.Params["notes"];
                if (notes == "null") notes = null;
                if (endPath == "null") endPath = null;                
                string parameters = HttpContext.Current.Request.Params["parameters"];
                string subtype = HttpContext.Current.Request.Params["subtype"];
                string isRegisteredString = HttpContext.Current.Request.Params["isRegistered"];
                bool isRegistered = bool.Parse(isRegisteredString);

                JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                string[] paramsArray = json_serializer.Deserialize<string[]>(parameters);

                if (Request.Content.IsMimeMultipartContent("form-data"))
                {
                    return Ok(await _fileManager.SaveFile(user, Request, instanceCode, instanceType, paramsArray, isRegistered, notes, subtype, endPath));
                }
                else
                    return null;
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }

        /// <summary>
        /// Método que mueve los ficheros entre las carpetas de pendientes de registro a registrados
        /// </summary>
        /// <param name="projectName"></param>
        /// <param name="registerName"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("MoveFiles")]
        public async Task<IHttpActionResult> MoveFiles(string projectName, string registerName)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.WRITE, HttpContext.Current.Request, false);

                string parameters = HttpContext.Current.Request.Params["parameters"];
                

                JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                string[] paramsArray = json_serializer.Deserialize<string[]>(parameters);

                if (Request.Content.IsMimeMultipartContent("form-data"))
                {
                    return Ok(await _fileManager.MoveFiles(user, Request, projectName, registerName, paramsArray));
                }
                else
                    return null;
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }


        [HttpPut]
        [Route("Files/{code}/State")]
        public IHttpActionResult UpdateFile(string code,[FromBody]IDictionary<string,object> stateDictionary)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.WRITE, HttpContext.Current.Request,false);
                
                return Ok(_fileManager.UpdateFileState(user,code, stateDictionary["FileState"]?.ToString(), stateDictionary["ReasonType"]?.ToString(), stateDictionary["ReasonObservations"]?.ToString()));
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }
       
        [HttpDelete]
        [Route("Files/{code}")]
        public IHttpActionResult DeleteFile(string code)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.DELETE, HttpContext.Current.Request,false);

                FilePrivateDTO file = _serviceFile.GetPrivateFile(code);

                if (file == null) throw new Exception("Fichero no encontrado.");

                FileManager.DeleteFile(file);

                return Ok();
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }

        [HttpGet]
        [Route("Files/Combo/FITXER_TIPUS_ESTAT")]
        public IHttpActionResult GetComboFileStates()
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.READ, HttpContext.Current.Request, false);

                return Ok(_serviceFile.WithUser(_serviceFile, user).GetComboFileState());
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }

        [HttpGet]
        [Route("Files/Combo/FITXER_TIPUS_INSTANCIA")]
        public IHttpActionResult GetComboFileInstanceTypes()
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.READ, HttpContext.Current.Request, false);

                return Ok(_serviceFile.WithUser(_serviceFile, user).GetAllComboFileInstanceType());
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }
        /// <summary>
        /// En el caso de los tipos de ficheros que pueden subirse en una isRegistered, pueden cambiar.
        /// Quizas en la fase de Convocatoria, se permitan unos tipos y en la de SOlicitudes otros.
        /// </summary>
        /// <param name="phase">Tipo de instancia, si se le pasa nula, se retornan todos los tipos</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Files/Combo/FITXER_TIPUS")]
        public IHttpActionResult GetComboFileTypes(string instanceType = null)
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.READ, HttpContext.Current.Request, false);

                if (instanceType == "null") instanceType = null;

                return Ok(_serviceFile.WithUser(_serviceFile, user).GetComboFileType(instanceType));
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }

        [HttpGet]
        [Route("Files/Combo/FITXER_MOTIU")]
        public IHttpActionResult GetComboFileRejectReasonTypes()
        {
            try
            {
                AUser user = BaseConfiguration.AuthorizationService.getAuthUserByTokenAsync(BaseConfiguration.ApiKey);

                user?.CheckPermissionRole(Constants.MI_SISTEMA, typeof(ServiceFile).Name, ActionType.READ, HttpContext.Current.Request, false);

                return Ok(_serviceFile.WithUser(_serviceFile, user).GetComboFileRejectReasonTypes());
            }
            catch (IException exception)
            {
                return ResponseMessage(Request.CreateResponse(exception.GetHttpStatusCode(), exception.GetErrorResponse()));
            }
            catch (Exception exception)
            {
                ErrorResponse _response = new ErrorResponse { code = "Error", error_description = exception.Message };
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, _response));
            }
        }


    }
}
