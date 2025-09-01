<template>
    <v-card>
        <!--VIB-22jul2025- items: valors que carregarà la taula-->
        <!--headers: textos que apareixen en la capçalera de cada columna-->
        <v-data-table
            :headers="headers"
            :items="documents"
            class="elevation-1"
            :items-per-page="50"
        >
          <template v-slot:item="{ item }">
              <tr class="documentRow">
                          <td>{{ item.SubType }}</td>
                          <td width="5%">{{item.Version}}</td>
                          <td>{{item.ContentType}}</td>
                          <td>{{ new Date(item.DateCreation).toLocaleDateString() }}</td>
                          <td>{{item.State}}</td>

                          <td>
                            <!--Check canviar estat-->
                            <v-checkbox
                              v-if="editarDocuments && item.State !== 'DESCARTAT'"
                              v-model="item.Descartar"
                              label="Descartar"
                              class="check">
                            </v-checkbox>

                              <!--Boto suprimir files-->
                              <v-icon
                                v-if="esborrarDocuments"
                                size="small"
                                @click="deleteItem(item)"
                              >
                                mdi-delete
                              </v-icon>
                          </td>

                          <td width="20%">
                              <v-select
                                v-if="item.State !== 'DESCARTAT'"
                                class="select"
                                label="Motiu"
                                :items="motius"
                                v-model="item.ReasonType"
                              ></v-select>
                              <span v-if="item.State === 'DESCARTAT'">{{ item.ReasonType }}</span>
                          </td>

                          <td>
                              <v-icon
                                v-if="item.State === 'DESCARTAT'"
                                size="small"
                                @click="desfer(item)"
                              >
                                mdi-undo
                              </v-icon>
                          </td>
                          <td>
                              <v-icon
                                size="small"
                                @click="download(item)"
                              >
                                mdi-eye
                              </v-icon>
                          </td>
              </tr>
          </template>
          <!--formulari per a afegir documents-->
          <template #bottom v-if="crear">
            <v-row> <br> </v-row>
            <v-row class="subtable-row-add">
              <v-col sm="1">
              </v-col>
              <v-col sm="3">
                <v-autocomplete
                      v-model="typeDocSelected"
                      label="Selecciona un tipus"
                      :items="tipus"
                      persistent-hint
                      return-object
                      single-line
                      item-title="DocumentoTipo"
                      item-value="DocumentoTipo"
                      @update:modelValue="activeFileBtn = true"
                      ></v-autocomplete> 
              </v-col>
              <v-col  sm="4">
                  <v-text-field v-model="notes" hide-details placeholder="Notes" class="" density="compact"
                     ></v-text-field>
              </v-col>
              <v-col sm="2">
                <v-btn :disabled="!activeFileBtn" @click="onPickFile">Pujar arxiu</v-btn>
                <input
                    type="file"
                    style="display: none"
                    ref="fileInput"
                    accept="*/*"
                    @change="onFilePicked"/>
              </v-col>
            </v-row> 
          </template>
        </v-data-table>

        <v-row>
          <v-col sm="12">
             <v-textarea
                      id="text-area-motiu"
                      counter
                      v-model="motiu"
                      label="Motiu per a descartar els documents seleccionats"
                    ></v-textarea>
          </v-col>
        </v-row>
         <v-card-actions>
              <v-spacer></v-spacer>
              <button
                class="btn btn-primary"
                variant="text"
                @click="descartar"
              >
                Descartar documents seleccionats
              </button>
          </v-card-actions>
    </v-card>

    <v-dialog v-model="emailDialog" max-width="700px">
          <v-card>
            <v-card-title class="text-h5">Enviar email</v-card-title>
             <v-card-text>
              <v-container class="finestra-modal">
                <v-row>
                  S'han descartat els documents seleccionats.<br><br>
                  Voleu enviar un correu a l'empresa amb la informació dels documents que han de tornar a enviar?
                </v-row>
              </v-container>
             </v-card-text>
            <v-card-actions>
              <v-spacer></v-spacer>
              <button
                class="btn btn-secondary" variant="text" @click="emailDialog=false">No enviar</button>
              <button
                class="btn btn-primary" variant="text" @click="sendMail">Enviar correu</button>
              <v-spacer></v-spacer>
            </v-card-actions>
          </v-card>
        </v-dialog>
</template>

<script>
import { userLogin } from '@/store/userLogin'
import { documentStore } from '@/store/document'
import { menu } from '@/store/menu'
import axios from 'axios'

const Create = {
      async fetch (reg) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //inicialitzar store document
            const store = documentStore()
            store.createHores(user.token, reg).then( (response) => {

              //convertir l'objecte en un array
              const nouArticle = Object.values(response)

              resolve({ nouArticle })

              }
            )
            
          }, 500)
        })
      },
    }

  const Delete = {
      async fetch (reg) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //inicialitzar store document
            const store = documentStore()
            store.deleteReg(user.token, reg).then( (response) => {

            resolve({ response })

              }
            )
            
          }, 500)
        })
      },
    }

    const Edit = {
      async fetch (reg) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //inicialitzar store document
            const store = documentStore()
            store.updateHores(user.token, reg).then( (response) => {

              //convertir l'objecte en un array
              const nouItem = Object.values(response)

              resolve({ nouItem })

              }
            )
            
          }, 500)
        })
      },
    }

    const GetDocuments = {
      async fetch (projecte) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.getDocumentsByProject(user.token, resourceToken, projecte).then( (response) => {
                
                //convertir l'objecte en un array
                const docs = Object.values(response)
                
                resolve({ docs })

                }
              )

            })
            
          }, 500)
        })
      },
    }

    const GetTypes = {
      async fetch () {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.getDocumentTypes(user.token, resourceToken).then( (response) => {
                
                //convertir l'objecte en un array
                const tipus = Object.values(response)

                resolve({ tipus })

                }
              )

            })
            
          }, 500)
        })
      },
    }

    const GetReasons = {
      async fetch () {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.getReasons(user.token, resourceToken).then( (response) => {
                
                //convertir l'objecte en un array
                const tipus = Object.values(response)

                resolve({ tipus })

                }
              )

            })
            
          }, 500)
        })
      },
    }

    const DescartarDoc = {
      async fetch (code, Model) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.setDocumentState(user.token, resourceToken, code, Model).then( (response) => {
                
                //convertir l'objecte en un array
                const res = Object.values(response)

                resolve({ res })

                }
              )

            })
            
          }, 500)
        })
      },
    }

      const SendMailDocuments = {
      async fetch (idProjecte) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.sendEmailDocuments(user.token, resourceToken, idProjecte)
                .then( (response) => {
                
                //convertir l'objecte en un array
                const res = Object.values(response)

                resolve({ res })

                }
              )

            })
            
          }, 500)
        })
      },
    }

    const SendFile = {
      async fetch (id, formData, type, fileName) {
        return new Promise(resolve => {
          setTimeout(() => {
            
            //inicialitzar store userLogin
            const userStore = userLogin()
            //constant amb les dades de l'usuari identificat
            const user = userStore.getUser()

            //VIB-10jul2025-store Menu per a recuperar el resource token de la pantalla
            const menuStore = menu()
            menuStore.GetResourceToken('projectes-pendents').then((resourceToken) => {

              //inicialitzar store document
              const storeDocument = documentStore()
              //cridar al mètode que torna tots els projectes de la base de dades
              storeDocument.uploadFile(user.token, resourceToken, formData, id, type, fileName)
                .then( (response) => {
                
                //convertir l'objecte en un array
                const res = Object.values(response)

                resolve({ res })

                }
              )

            })
            
          }, 500)
        })
      },
    }

export default {
  //Paràmetre que li passem al component des de l'element que fa la cridada
  props: ['projecte', 'crear', 'editarDocuments', 'esborrarDocuments'],

    data: () => ({
        headers: [
      //Títols per a les columnes de la taula
          {
            title: 'Tipus',
            align: 'start',
            sortable: true,
            key: 'SubType',
          },
          { title: 'Versió', key: 'Version', align: 'start', sortable: true },
          { title: 'Contingut', key: 'ContentType', align: 'start', sortable: true },
          { title: 'Data', key: 'DateCreation', align: 'start', sortable: true },
          { title: 'Estat', key: 'State', align: 'start', sortable: true },

          //Columna per als controls per a descartar documents: 
          { title: 'Descartar', key: 'actions', sortable: false },
          { title: 'Motiu', key: 'combo', sortable: false },
          { title: 'Desfer', key: 'desfer', sortable: false },
          { title: 'Veure', key: 'veure', sortable: false },

      ],
      documents: [],
      tipus: [],
      motius: [],
      motiu: '',
      activeFileBtn: false,
      hores_data: '',
      hores_num: 0,
      typeDocSelected: [],
      emailDialog: false,
      itemIndex: -1,
      itemToDelete: [],
      itemToEdit: [],
      nouDocument: {},
      sending: false,
      file: null,
      notes: '',
    }),
  created() {
    
    console.log('Projecte: ')
    console.log(this.projecte)
    GetDocuments.fetch(this.projecte.Id).then(({ docs }) => {

            console.log('DOCUMENTS:')
            console.log(docs)
            //VIB-23jul2025-Afegir un camp per a marcar registres com a descartats
            docs.forEach(element => {
              element.Descartar = false
              this.documents.push(element)
            });
      })


    GetTypes.fetch().then(({ tipus }) => {

        console.log('TIPUS DE DOCUMENTS:')
        console.log(tipus)
        this.tipus = tipus

      })

    GetReasons.fetch().then(({ tipus }) => {

        console.log('MOTIUS DESCARTAR:')
        console.log(tipus)
        this.motius = tipus
      })

  },
  methods: {
    
    descartar() {

      let marcat = false
      this.documents.forEach(element => {
              if(element.Descartar) {
                  marcat = true
              }
            });
            
      if (marcat) {
        if (this.motiu !== '') {
          let descartats = false

          const llista = []
          this.documents.forEach(element => {
                  if(element.Descartar) {
                      if(element.ReasonType !== null) {
                          const Model= { ReasonType:element.ReasonType
                                                  , ReasonObservations:this.motiu
                                                  , FileState:"DESCARTAT" }
                          DescartarDoc.fetch(element.Code, Model).then(({ res }) => {
                                    element.ReasonObservations=this.motiu
                                    element.State="DESCARTAT"
                           })
                           descartats = true
                      } else {
                        alert('Seleccioneu un motiu per a descartar el document ' + element.SubType)
                      }

                  }
                  llista.push(element)
                });

                if (descartats) {
                  //Enviar email a l'empresa
                  this.emailDialog = true
                }

            this.documents= []
            llista.forEach(element => {
              this.documents.push(element)
            });
        } else {
          alert('Heu d\'escriure un motiu per a descartar els documents seleccionats.')
        }
      } else {
        alert('Marqueu algun document per a descartar des de la columna de la dreta.')
      }
        
    },

    desfer(element) {
      //VIB-23jul2025-Tornar el document al estat REGISTRAT
      const Model= { ReasonType:'Altre'
                    , ReasonObservations:'Tornar a l\'estat anterior'
                    , FileState:"REGISTRAT" }
      DescartarDoc.fetch(element.Code, Model).then(({ res }) => {
                                                        const index = this.documents.indexOf(element)
                                                        element.ReasonType='Altre'
                                                        element.ReasonObservations='Tornar a l\'estat anterior'
                                                        element.State='REGISTRAT'
                                                        this.documents[index] = Object.assign({}, element)
                                                  })
    },

    download(item) {
      console.log('Download item:')
      console.log(item)
      var Code = item.Code;
      var Name = item.Name;
      //inicialitzar store userLogin
      const userStore = userLogin()
      //constant amb les dades de l'usuari identificat
      const user = userStore.getUser()

      try {

          axios({
            url: this.getUrl('/Files/' + Code),
            method: 'GET',
            responseType: 'blob',
            headers: {
              [this.authKey]: ((this.user != null) ? 'Bearer ' + user.token : null)
            }
          }).then((response) => {

            let blob = new Blob([response.data], { type: response.data.type }), url = window.URL.createObjectURL(blob)
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', Name); //or any other extension
            link.style.display = 'none';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            URL.revokeObjectURL(url);

          });

      } catch (error) {
        console.error("Download error: ", error)
      }

    },

    sendMail() {
      console.log('Enviar correu a ' + this.projecte.email_contacto)
      this.emailDialog = false
      SendMailDocuments.fetch(this.projecte.Id).then(({ res }) => {
                                    console.log('RESULTAT ENVIAMENT EMAIL:')
                                    console.log(res)
                                    alert('Correu enviat a ' + this.projecte.email_contacto)
                           })
    },

    //VIB - 28jul2025 - Mètodes per a pujar arxius
      onPickFile () {
          this.activeFileBtn = false
          console.log('Tipus arxiu seleccionat: ')
          console.log(this.typeDocSelected)
          //Comprovar que les versions anteriors han estat descartades
          let totsDescartats = true
          this.documents.forEach((item)=>{
            if (item.SubType === this.typeDocSelected.DocumentoTipo) {
              if (item.State !== 'DESCARTAT') totsDescartats = false
            }
          })
          if (totsDescartats) {
            this.$refs.fileInput.click()
          } else {
            alert ('Heu de descartar primer els altres documents del tipus ' + this.typeDocSelected.DocumentoTipo)
          }
        },

      onFilePicked (event) {
          const files = event.target.files
          let filename = files[0].name
          const fileReader = new FileReader()
          fileReader.addEventListener('load', () => {
            this.imageUrl = fileReader.result
          })
          fileReader.readAsDataURL(files[0])
          this.file = files[0]

          let extension = filename.split('.')[1]
          extension = extension.toLowerCase()
          console.log('Selected file:')
          console.log(filename)
          let docOk = false
          switch (this.typeDocSelected.DocumentoTipo) {
            case "PRESSUPOST":
              if ((extension != "xls") && (extension != "xlsx") && (extension != "csv")) {
                  alert("La extensió de l'arxiu " + this.file.name + " no és correcta. Es necessita un arxiu Excel (xls, xlsx, csv) per al PRESSUPOST")
                  this.activeFileBtn = true
              } else {
                docOk = true
              }
              break
            default:
              if (extension != "pdf") {
                  alert("La extensió de l'arxiu " + this.file.name + " no és correcta. El document " + this.typeDocSelected.DocumentoTipo + " ha de ser un PDF.")
                  this.activeFileBtn = true
              } else {
                docOk = true
              }
          }
          if (docOk) {
            this.sendFile()
          }
        },

      sendFile() {

            //VIB - 28jul2025 - Enviar l'arxiu pel mètode POST

            let formData = new FormData();
            formData.append('file', this.file);
            formData.append('notes', this.notes);
            formData.append('documento', this.typeDocSelected.DocumentoTipo);
            formData.append('isRegistered', 'false');
            const parameters = []
            parameters.push('Pendent Registre');
            formData.append('parameters', JSON.stringify(parameters));
            formData.append('subtype', this.typeDocSelected.DocumentoTipo);

            SendFile.fetch(this.projecte.Id, formData, 'Fitxer', this.file.name).then(({ res }) => {
                                    console.log('RESULTAT ENVIAMENT ARXIU:')
                                    console.log(res)
                                    const idDoc=res[0]
                                    if (idDoc) {
                                      const doc = {}
                                      doc.Id = res[0]
                                      doc.Code = res[1]
                                      doc.InstanceType = res[2]
                                      doc.InstanceCode = res[3]
                                      doc.Name = res[4]
                                      doc.Version = res[11]
                                      doc.SubType = res[9]
                                      doc.State = res[12]
                                      doc.Notes = res[15]
                                      doc.Fase = "Pendent Registre"
                                      doc.Extension = res[5]
                                      doc.DateCreation = res[19]
                                      
                                      doc.Descartar = false
                                      doc.ReasonType = ""
                                      doc.ReasonObservations = ""

                                      this.documents.push(doc)
                                    }
                           })

            this.activeFileBtn = true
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

    save() {

      this.nouRegHores.cod_parte = this.part.cod_parte
      this.nouRegHores.cod_operari = this.operariSelected.cod_operari
      this.nouRegHores.nom = this.operariSelected.den_operari
      this.nouRegHores.numhores = this.hores_num
      console.log('Guardar reg hores:')
      console.log(this.nouRegHores)

      //Creació nou registre
      Create.fetch(this.nouRegHores).then(({ nouArticle }) => {

        const btn = document.getElementById('add-btn')
        btn.setAttribute('disabled', 'disabled')
        this.typeDocSelected = undefined
        this.hores_num = 0
      })

      //Afegim a l'array el nou element
      //VIB-22ago2024-Fem push definint els camps del nou article. Si fem push de l'objecte sencer es crea un punter a l'objecte.
      //Si repetim l'opearació amb un altre registre, la llista mostrarà el mateix registre repetit en les dues posicions.
      this.documents.push({
        cod_parte: this.nouRegHores.cod_parte,
        cod_operari: this.nouRegHores.cod_operari,
        nom: this.nouRegHores.nom,
        data: this.nouRegHores.data,
        numhores: this.nouRegHores.numhores
      })
    },

  }
}
</script>
