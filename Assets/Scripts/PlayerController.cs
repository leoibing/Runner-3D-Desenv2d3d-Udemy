using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRG; //corpo rigido do player
    private Animator playerAnim; //controla a animação
    private AudioSource playerAudio; //toca os sons do player jump e hit

    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public float jumpForce=10f; //força do pulo
    //public float gravityModifier = 1f; //gravidade do jogo
    public bool isOnGround = true; //verifica se o player estão no chão
    public AudioClip jumpSound;
    public AudioClip crashSound;

    void Start()
    {
        playerRG = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        //Physics.gravity *= gravityModifier;
    }

    void Update()
    {

        float space = Input.GetAxis("Jump");
        if (space!=0 && isOnGround && !GameController.gameOver)
        {
            playerAudio.PlayOneShot(jumpSound);
            playerAnim.SetTrigger("Jump_trig");
            playerRG.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            dirtParticle.Stop();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtParticle.Play();
        }else if (collision.gameObject.CompareTag("Obstacles"))
        {
            //seta fim de jogo
            GameController.gameOver = true; 
            //seta animação de morte
            playerAnim.SetBool("Death_b",true);
            playerAnim.SetInteger("DeathType_int", 1);
            //ativa a partícula
            explosionParticle.Play();
            dirtParticle.Stop();
            //toca o som
            playerAudio.PlayOneShot(crashSound,0.5f);
            Invoke("GoGameOver",1f);
        }
    }

    void GoGameOver()
    {
        //salvar os dados do jogo
        GameController.SaveData();
        SceneManager.LoadScene("GameOver");
    }
}
