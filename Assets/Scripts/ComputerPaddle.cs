using UnityEngine;

public class ComputerPaddle : Paddle
{

    // reference to the ball
    public Rigidbody2D ball;
    private void FixedUpdate()
    {
        if (this.ball.linearVelocity.x > 0.0f)
        {
            if (this.ball.position.y > this.transform.position.y) // if ball position is greater then paddle position
            {
                _rigidbody.AddForce(Vector2.up * this.speed);
            }
            else if (this.ball.position.y < this.transform.position.y)
            {
                _rigidbody.AddForce(Vector2.down * this.speed);
            }
            else
            {
                if (this.transform.position.y > 0.0f)
                {
                    _rigidbody.AddForce(Vector2.down* this.speed);
                }
                else if(this.transform.position.y < 0.0f)
                {
                    _rigidbody.AddForce(Vector2.up* this.speed);
                }


            }
        }
    }
}
