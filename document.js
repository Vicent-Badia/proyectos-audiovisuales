import { defineStore } from 'pinia'
import axios from 'axios'

//VIB-29feb2024-Classe amb propietats (state) i funcions (actions)
//consulta l'API per a extreure els operaris de la base de dades
//Cridades al backend amb Axios.

export const documentStore = defineStore('documentStore', {
    state: () => ({ 
        
     }),
    getters: {
      
    },
    actions: {

      async getDocumentsByProject(token, resourceToken, projectId) {

            try {
      
              const url = this.getUrl('/Files/Instance/'+projectId+'?isRegistered=false')  
              console.log ("llamada al back DOCUMENTS DEL PROJECTE")     
              return new Promise((resolve, reject) => {
                axios(url, {
                  method: "get",
                  headers: {
                      'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                  }
                }).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error recuperant els documents del projecte: ' + error)
          }
      
      },

      async getDocumentTypes(token, resourceToken) {

            try {
      
              //const url = this.getUrl('/TipoDocumentos/Filtered')     
              //VIB-28jul2025-Filtrar tipus documents sols fase Pendent Registre
              const url = this.getUrl('/TipoDocumentos/Filtered?fase=Pendent%20Registre') 
              return new Promise((resolve, reject) => {
                axios(url, {
                  method: "get",
                  headers: {
                      'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                  }
                }).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    this.items = response.data
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error recuperant els tipus de documents: ' + error)
          }
      
      },

      async getReasons(token, resourceToken) {

            try {
      
              const url = this.getUrl('/Files/Combo/FITXER_MOTIU')       
              return new Promise((resolve, reject) => {
                axios(url, {
                  method: "get",
                  headers: {
                      'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                  }
                }).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    this.items = response.data
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error recuperant els motius per a refusar documents: ' + error)
          }
      
      },

      async setDocumentState(token, resourceToken, code, Model) {

            try {
      
              const url = this.getUrl('/Files/'+code+'/State')       

              return new Promise((resolve, reject) => {
                
                axios.put(url, Model, {
                  headers: {
                    'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                    }
                    }
                  ).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error canviant estat del document: ' + error)
          }
      
      },


      async sendEmailDocuments(token, resourceToken, idProjecte) {

            try {
      
              const url = this.getUrl('/emailEmpresa/'+idProjecte)       

              return new Promise((resolve, reject) => {
                
                axios(url, {
                  method: "get",
                  headers: {
                      'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                  }
                }).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error enviant email al contacte de l\'empresa: ' + error)
          }
      
      },

      async sendRegistrationEmail(token, resourceToken, idProjecte) {

            try {
      
              const url = this.getUrl('/emailRegistreProjecte/'+idProjecte)       

              return new Promise((resolve, reject) => {
                
                axios(url, {
                  method: "get",
                  headers: {
                      'Authorization': 'Bearer ' + token,
                      'Content-Type': 'application/json',
                      'resourceToken': resourceToken,
                  }
                }).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error enviant email al contacte de l\'empresa: ' + error)
          }
      
      },

      async uploadFile(token, resourceToken, formData, id, type, fileName) {

            try {

              const url = this.getUrl('/Files/'+id+'?instanceType='+type+'&fileName='+fileName)       

              return new Promise((resolve, reject) => {
                
                axios.post(url, formData, {
                  headers: {
                    'Authorization': 'Bearer ' + token,
                      'Content-Type': 'multipart/form-data'
                      //'resourceToken': resourceToken,
                    }
                    }
                  ).then((response) => {
          
                  if(response.data!==null && typeof response.data!=='undefined')
                  {
                    resolve(response.data)
                  }
                }).catch(error => {
                  console.log(error);
                  reject(error);
                });
              });
      
            } catch (error) {
              alert('Error enviant el document: ' + error)
          }

      },


      getUrl(path) {
        let url = ''
        if (import.meta.env.VITE_ENV === 'DEV') {
          url = import.meta.env.VITE_BACK_API_URL_DEV + path
        } else if (import.meta.env.VITE_ENV === 'PRE') {
          url = import.meta.env.VITE_BACK_API_URL_PRE + path
        } else if (import.meta.env.VITE_ENV === 'PRO') {
          url = import.meta.env.VITE_BACK_API_URL_PRO + path
        } 

        return url
      },

    }, //actions
})